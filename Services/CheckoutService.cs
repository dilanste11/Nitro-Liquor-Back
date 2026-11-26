using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Checkout;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public interface ICheckoutService
    {
        Task<int> ProcessCheckoutAsync(int userId, CheckoutRequestDTO request);
    }

    public class CheckoutService : ICheckoutService
    {
        private readonly BusinessManagementNitroContext _context;

        public CheckoutService(BusinessManagementNitroContext context)
        {
            _context = context;
        }

        public async Task<int> ProcessCheckoutAsync(int userId, CheckoutRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Crear el Movimiento
                var movement = new Movement
                {
                    OrderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}",
                    OrderDate = DateTime.Now,
                    Type = "VENTA",
                    Total = request.TotalAmount,
                    BuyerId = userId,
                    ResponsibleId = userId,
                    PaymentFormId = request.PaymentFormId,
                    ShippingMethodId = request.ShippingMethodId,
                    Status = 1 // 1 = Pendiente / Activo
                };

                _context.Movements.Add(movement);
                await _context.SaveChangesAsync();

                // 2. Crear los Detalles del Movimiento (Productos)
                foreach (var item in request.Items)
                {
                    var detail = new MovementDetail
                    {
                        MovementId = movement.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Subtotal = item.Subtotal
                    };
                    _context.MovementDetails.Add(detail);

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Quantity -= item.Quantity;
                        _context.Products.Update(product);
                    }
                }

                // 3. Crear el Detalle de la Dirección (movement_address_detail)
                var movementAddress = new MovementAddressDetail
                {
                    MovementId = movement.Id,
                    CreatedAt = DateTime.Now,
                    Type = "ENVÍO"
                };

                if (request.AddressOption == "saved" && request.SavedAddressId.HasValue)
                {
                    var savedAddress = await _context.UserAddresses
                        .FirstOrDefaultAsync(a => a.Id == request.SavedAddressId.Value && a.UserId == userId);

                    if (savedAddress == null) throw new Exception("Dirección guardada no encontrada.");

                    movementAddress.Document = savedAddress.Document;
                    movementAddress.Name = savedAddress.FirstName ?? "N/A";
                    movementAddress.LastName = savedAddress.LastName ?? "N/A";
                    movementAddress.PhoneNumber = savedAddress.Phone;
                    movementAddress.CompanyName = savedAddress.CompanyName;
                    movementAddress.Address1 = savedAddress.AddressLine1;
                    movementAddress.Address2 = savedAddress.AddressLine2;
                    movementAddress.City = savedAddress.City;
                    movementAddress.State = savedAddress.State;
                    movementAddress.Country = savedAddress.Country;
                    movementAddress.PostalCode = savedAddress.PostalCode;

                    var user = await _context.Users.FindAsync(userId);
                    movementAddress.Email = user?.Email;
                }
                else if (request.AddressOption == "new" && request.NewAddressData != null)
                {
                    var newAddr = request.NewAddressData;
                    movementAddress.Document = newAddr.Document;
                    movementAddress.Name = newAddr.Name;
                    movementAddress.LastName = newAddr.LastName;
                    movementAddress.Email = newAddr.Email;
                    movementAddress.PhoneNumber = newAddr.PhoneNumber;
                    movementAddress.CompanyName = newAddr.CompanyName;
                    movementAddress.Address1 = newAddr.AddressLine1;
                    movementAddress.Address2 = newAddr.AddressLine2;
                    movementAddress.City = newAddr.City;
                    movementAddress.State = newAddr.State;
                    movementAddress.Country = newAddr.Country;
                    movementAddress.PostalCode = newAddr.PostalCode;
                }
                else
                {
                    throw new Exception("Datos de dirección de envío inválidos.");
                }

                _context.MovementAddressDetails.Add(movementAddress);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // 4. Retornar el ID generado de la orden
                return movement.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}