using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Inventory;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly BusinessManagementNitroContext _context;

        public InventoryService(BusinessManagementNitroContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SuggestedOrderItemDTO>> GetSuggestedOrderAsync()
        {
            // 1. Buscamos productos cuyo stock actual sea igual o menor al stock mínimo permitido
            // Usamos ?? 0 para evitar errores si los campos de la BD están vacíos
            var productsToOrder = await _context.Products
                .Include(p => p.Supplier)
                .Where(p => (p.Quantity ?? 0) <= (p.StockMinimum ?? 0))
                .ToListAsync();

            // 2. Transformamos el resultado y calculamos la cantidad sugerida
            var suggestedOrder = productsToOrder.Select(p => new SuggestedOrderItemDTO
            {
                ProductId = p.Id,
                ProductName = p.Name,
                ProviderName = p.Supplier != null ? p.Supplier.Name : "Sin Proveedor",

                // Agregamos ?? 0 para convertir de int? a int de forma segura
                CurrentStock = p.Quantity ?? 0,
                MinStock = p.StockMinimum ?? 0,
                MaxStock = p.StockMaximum ?? 0,

                // Calculamos usando los mismos valores seguros
                QuantityToOrder = (p.StockMaximum ?? 0) - (p.Quantity ?? 0)
            }).ToList();

            return suggestedOrder;
        }
    }
}