using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Movements;
using NitroLiquor.API.Models;
using NitroLiquor.API.Services.Interfaces;
// using NitroLiquor.API.DTOs.Checkout; // Descomenta si MyOrderResponseDTO está en la carpeta Checkout

namespace NitroLiquor.API.Services
{
    public class MovementService : IMovementService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public MovementService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<bool> CreateMovementAsync(MovementCreateDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var movement = _mapper.Map<Movement>(dto);
                movement.Status = 4;
                _context.Movements.Add(movement);
                await _context.SaveChangesAsync();

                foreach (var detailDto in dto.Details)
                {
                    var detail = _mapper.Map<MovementDetail>(detailDto);
                    detail.MovementId = movement.Id;
                    _context.MovementDetails.Add(detail);

                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        if (movement.Type == "VENTA")
                        {
                            product.Quantity -= detail.Quantity;
                        }
                        else
                        {
                            product.Quantity += detail.Quantity;
                        }
                        _context.Products.Update(product);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Error al procesar el movimiento: " + ex.Message);
            }
        }

        public async Task<IEnumerable<MovementResponseDTO>> GetAllAsync()
        {
            var movements = await _context.Movements
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MovementResponseDTO>>(movements);
        }

        public async Task<MovementResponseDTO> GetByIdAsync(int id)
        {
            var movement = await _context.Movements
                .Include(m => m.MovementDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movement == null) throw new Exception("Movimiento no encontrado");

            return _mapper.Map<MovementResponseDTO>(movement);
        }

        // ====================================================================
        // NUEVO MÉTODO: HISTORIAL DE PEDIDOS DEL CLIENTE
        // ====================================================================
        public async Task<IEnumerable<MyOrderResponseDTO>> GetMyOrdersAsync(int userId)
        {
            // Buscamos los movimientos de tipo VENTA donde el comprador sea el usuario logueado
            return await _context.Movements
                .Where(m => m.BuyerId == userId && m.Type == "VENTA")
                .OrderByDescending(m => m.OrderDate) // Los más recientes primero
                .Select(m => new MyOrderResponseDTO
                {
                    Id = m.Id,
                    OrderNumber = m.OrderNumber,
                    OrderDate = m.OrderDate,
                    Total = m.Total,
                    Status = m.Status,
                    ItemsCount = m.MovementDetails.Sum(md => md.Quantity) // Sumamos la cantidad de botellas
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, byte newStatus)
        {
            var movement = await _context.Movements
                .Include(m => m.MovementDetails) // Lo incluimos por si vas a manejar cancelaciones y devolver stock
                .FirstOrDefaultAsync(m => m.Id == orderId);

            if (movement == null) return false;

            // Lógica opcional para devolver el inventario si el pedido se cancela (Estado 5)
            if (newStatus == 5 && movement.Status != 5)
            {
                foreach (var detail in movement.MovementDetails)
                {
                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.Quantity += detail.Quantity; // Devolvemos las botellas
                        _context.Products.Update(product);
                    }
                }
            }

            movement.Status = newStatus;
            _context.Movements.Update(movement);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MovementResponseDTO>> GetEcommerceOrdersAsync()
        {
            var movements = await _context.Movements
                // Filtramos: Que sea VENTA y que provenga del E-commerce (ej. tiene un Buyer)
                .Where(m => m.Type == "VENTA" && m.BuyerId != null)
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<MovementResponseDTO>>(movements);
        }
    }
}