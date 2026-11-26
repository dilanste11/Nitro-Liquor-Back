using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.SupplierOrders;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class SupplierOrderService : ISupplierOrderService
    {
        private readonly BusinessManagementNitroContext _context;

        public SupplierOrderService(BusinessManagementNitroContext context)
        {
            _context = context;
        }

        public async Task<bool> ProcessSupplierOrderAsync(SupplierOrderCreateDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalAmount = 0;

                // 1. Crear el encabezado de la orden de compra
                var supplierOrder = new SupplierOrder
                {
                    DateGeneration = DateTime.Now,
                    OrderType = dto.OrderType,
                    Observation = dto.Observation,
                    Total = 0, // Se calcula más adelante
                    SupplierId = dto.SupplierId,
                    ResponsibleId = dto.ResponsibleId,
                    // Establecemos Status = 3 (Recibido) porque estamos ingresando el stock inmediatamente
                    Status = 3
                };

                _context.SupplierOrders.Add(supplierOrder);
                await _context.SaveChangesAsync(); // Guardamos para generar el ID

                // 2. Procesar los detalles y sumar al inventario
                foreach (var detailDto in dto.Details)
                {
                    var product = await _context.Products.FindAsync(detailDto.ProductId);

                    if (product == null)
                        throw new Exception($"El producto con ID {detailDto.ProductId} no existe.");

                    // SUMAR al inventario usando ?? 0 para prevenir errores de nulos
                    product.Quantity = (product.Quantity ?? 0) + detailDto.Quantity;

                    // Calcular subtotal de este producto
                    decimal subtotal = detailDto.Quantity * detailDto.UnitCost;

                    // Crear el detalle de la orden
                    var supplierOrderDetail = new SupplierOrderDetail
                    {
                        SupplierOrderId = supplierOrder.Id,
                        ProductId = detailDto.ProductId,
                        Quantity = detailDto.Quantity,
                        Subtotal = subtotal
                    };

                    _context.SupplierOrderDetails.Add(supplierOrderDetail);
                    totalAmount += subtotal;
                }

                // 3. Actualizar el costo total de la orden
                supplierOrder.Total = totalAmount;

                // 3. Actualizar el costo total de la orden
                supplierOrder.Total = totalAmount;
                await _context.SaveChangesAsync();

                // 4. REGISTRO EN EL KARDEX (Tabla Movement)
                // Es obligatorio para que la compra aparezca en tu historial y cuadre la caja
                var movement = new Movement
                {
                    OrderNumber = $"COMP-{supplierOrder.Id}", // Vinculamos visualmente el ID de la orden
                    OrderDate = DateTime.Now,
                    PaymentDate = DateTime.Now,
                    Type = "COMPRA",
                    Note = dto.Observation ?? $"Ingreso de mercancía al proveedor {dto.SupplierId}",
                    Total = totalAmount,
                    ResponsibleId = dto.ResponsibleId,
                    PaymentFormId = 1, // Asignamos Efectivo por defecto o puedes agregarlo al DTO luego
                    Status = 1,
                    MovementDetails = new List<MovementDetail>()
                };

                foreach (var detailDto in dto.Details)
                {
                    movement.MovementDetails.Add(new MovementDetail
                    {
                        ProductId = detailDto.ProductId,
                        Quantity = detailDto.Quantity,
                        Subtotal = detailDto.Quantity * detailDto.UnitCost
                    });
                }

                _context.Movements.Add(movement);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // Confirmamos los cambios

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // Revertimos si hay algún fallo
                throw new Exception(ex.Message);
            }
        }
    }
}