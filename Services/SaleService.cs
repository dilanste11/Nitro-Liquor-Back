using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Sales;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class SaleService : ISaleService
    {
        private readonly BusinessManagementNitroContext _context;

        public SaleService(BusinessManagementNitroContext context)
        {
            _context = context;
        }

        public async Task<bool> ProcessPosSaleAsync(SaleCreateDTO saleDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalAmount = 0;

                // 1. Crear el encabezado del movimiento (Venta)
                var movement = new Movement
                {
                    // Generamos un número de orden único basado en la fecha y hora
                    OrderNumber = $"POS-{DateTime.Now:yyyyMMddHHmmssfff}",
                    OrderDate = DateTime.Now,
                    PaymentDate = DateTime.Now,
                    Type = "SALE", // Clasificación de la transacción
                    Note = saleDto.Note,
                    Total = 0, // Lo calculamos enseguida
                    BuyerId = saleDto.BuyerId,
                    ResponsibleId = saleDto.ResponsibleId,
                    PaymentFormId = saleDto.PaymentFormId,
                    Status = 2 // 2 = Pagado (Al ser POS, el pago es inmediato)
                };

                _context.Movements.Add(movement);
                await _context.SaveChangesAsync();

                // 2. Procesar los detalles y descontar inventario
                foreach (var detailDto in saleDto.Details)
                {
                    var product = await _context.Products.FindAsync(detailDto.ProductId);

                    if (product == null)
                        throw new Exception($"El producto con ID {detailDto.ProductId} no existe.");

                    // Validar stock usando el operador ?? 0 que aprendimos
                    if ((product.Quantity ?? 0) < detailDto.Quantity)
                        throw new Exception($"Stock insuficiente para el producto: {product.Name}. Stock actual: {product.Quantity}");

                    // Descontar inventario
                    product.Quantity -= detailDto.Quantity;

                    // Calcular subtotal
                    decimal subtotal = detailDto.Quantity * detailDto.UnitPrice;

                    // Crear el detalle del movimiento
                    var movementDetail = new MovementDetail
                    {
                        MovementId = movement.Id,
                        ProductId = detailDto.ProductId,
                        Quantity = detailDto.Quantity,
                        Subtotal = subtotal // Tu tabla solo pide Subtotal, no UnitPrice
                    };

                    _context.MovementDetails.Add(movementDetail);
                    totalAmount += subtotal;
                }

                // 3. Actualizar el total real de la factura
                movement.Total = totalAmount;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // Guardamos definitivamente

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // Revertimos todo si falla
                throw new Exception(ex.Message);
            }
        }
        public async Task<bool> ProcessEcommerceOrderAsync(EcommerceOrderCreateDTO orderDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. NUEVO: Validar que la dirección de envío exista y pertenezca a este cliente
                var userAddress = await _context.UserAddresses.FindAsync(orderDto.SelectedUserAddressId);
                if (userAddress == null || userAddress.UserId != orderDto.BuyerId)
                    throw new Exception("La dirección de envío seleccionada no es válida o no pertenece al usuario.");

                decimal totalAmount = 0;

                // 2. Crear el encabezado del movimiento (ECOMMERCE)
                var movement = new Movement
                {
                    OrderNumber = $"ECO-{DateTime.Now:yyyyMMddHHmmssfff}",
                    OrderDate = DateTime.Now,
                    Type = "ECOMMERCE",
                    Note = orderDto.Note,
                    Total = 0,
                    BuyerId = orderDto.BuyerId,
                    ResponsibleId = 1, // ID del sistema o administrador automático
                    PaymentFormId = orderDto.PaymentFormId,
                    ShippingMethodId = orderDto.ShippingMethodId,
                    Status = 1 // 1 = Pendiente
                };

                _context.Movements.Add(movement);
                await _context.SaveChangesAsync(); // Guardamos para obtener el ID del movimiento

                // 3. NUEVO: Crear el "Snapshot" (foto) de la dirección en movement_address_detail
                var addressSnapshot = new MovementAddressDetail
                {
                    MovementId = movement.Id, // Vinculamos la dirección a esta venta exacta
                    Document = userAddress.Document,
                    Name = userAddress.FirstName,
                    LastName = userAddress.LastName,
                    PhoneNumber = userAddress.Phone,
                    CompanyName = userAddress.CompanyName,
                    Address1 = userAddress.AddressLine1,
                    Address2 = userAddress.AddressLine2,
                    City = userAddress.City,
                    State = userAddress.State,
                    Country = userAddress.Country,
                    PostalCode = userAddress.PostalCode,
                    Type = userAddress.Type,
                    CreatedAt = DateTime.Now
                };

                _context.MovementAddressDetails.Add(addressSnapshot);

                // 4. Procesar detalles y descontar inventario
                foreach (var detailDto in orderDto.Details)
                {
                    var product = await _context.Products.FindAsync(detailDto.ProductId);

                    if (product == null)
                        throw new Exception($"El producto con ID {detailDto.ProductId} no existe.");

                    if ((product.Quantity ?? 0) < detailDto.Quantity)
                        throw new Exception($"Stock insuficiente para el producto: {product.Name}.");

                    product.Quantity -= detailDto.Quantity;

                    decimal subtotal = detailDto.Quantity * detailDto.UnitPrice;

                    var movementDetail = new MovementDetail
                    {
                        MovementId = movement.Id,
                        ProductId = detailDto.ProductId,
                        Quantity = detailDto.Quantity,
                        Subtotal = subtotal
                    };

                    _context.MovementDetails.Add(movementDetail);
                    totalAmount += subtotal;
                }

                // 5. Actualizar el total de la factura
                movement.Total = totalAmount;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }
    }
}