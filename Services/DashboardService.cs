using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.Models;
using NitroLiquor.API.Services;
using System.Globalization;

public class DashboardService : IDashboardService
{
    private readonly BusinessManagementNitroContext _context;

    public DashboardService(BusinessManagementNitroContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDTO> GetDashboardStatsAsync()
    {
        // Calculamos el inicio y fin del mes actual para que SQL lo entienda sin problemas
        var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddSeconds(-1);

        // 1. Ventas del mes (Usamos rangos de fecha >= y <=, que es amigable para SQL)
        var monthlySales = await _context.Movements
            .Where(m => m.Type == "VENTA" &&
                        m.Status != 5 &&
                        m.OrderDate >= startOfMonth &&
                        m.OrderDate <= endOfMonth)
            .SumAsync(m => m.Total);

        var totalOrders = await _context.Movements
            .CountAsync(m => m.Type == "VENTA" &&
                             m.Status != 5 &&
                             m.OrderDate >= startOfMonth &&
                             m.OrderDate <= endOfMonth);

        // 2. Día que más venden (Traemos solo las fechas a memoria y luego las agrupamos en C#)
        var validDates = await _context.Movements
            .Where(m => m.Type == "VENTA" && m.Status != 5 && m.OrderDate != null)
            .Select(m => m.OrderDate)
            .ToListAsync();

        var bestDayGroup = validDates
            .Where(d => d.HasValue)
            .GroupBy(d => d.Value.DayOfWeek)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .FirstOrDefault();

        string bestDayName = bestDayGroup != null
            ? CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.GetDayName(bestDayGroup.Day)
            : "Aún no hay datos";

        // 3. Producto más vendido (Top Product)
        var topProduct = await _context.MovementDetails
            .Where(md => md.Movement.Type == "VENTA" && md.Movement.Status != 5)
            .GroupBy(md => new { md.ProductId, md.Product.Name })
            .Select(g => new { Name = g.Key.Name, TotalSold = g.Sum(md => md.Quantity) })
            .OrderByDescending(g => g.TotalSold)
            .FirstOrDefaultAsync();

        // 4. Producto más caro (NOTA: Si tu propiedad se llama PriceSale, cámbiala aquí)
        var mostExpensive = await _context.Products
            .OrderByDescending(p => p.PriceSale)
            .Select(p => new { p.Name, p.PriceSale })
            .FirstOrDefaultAsync();

        // 5. Alertas de inventario (Stock menor o igual a 5)
        var lowStock = await _context.Products
            .Where(p => p.StockMinimum <= p.StockMinimum) // Asumiendo que tu propiedad se llama Stock
            .OrderBy(p => p.StockMinimum)
            .Take(6) // Mostramos máximo 6 en la tarjeta
            .Select(p => new LowStockItemDTO { Name = p.Name, Stock = p.StockMinimum ?? 0 })
            .ToListAsync();

        // 6. Gráfico de ventas (Últimos 7 días)
        var sevenDaysAgo = DateTime.Now.Date.AddDays(-6); // Hoy y 6 días atrás = 7 días
        var recentSales = await _context.Movements
            .Where(m => m.Type == "VENTA" && m.Status != 5 && m.OrderDate >= sevenDaysAgo)
            .Select(m => new { m.OrderDate, m.Total })
            .ToListAsync();

        // Agrupamos en memoria para que SQL no se queje
        var last7DaysSales = Enumerable.Range(0, 7)
            .Select(i => sevenDaysAgo.AddDays(i))
            .Select(date => new DailySaleDTO
            {
                Date = date.ToString("dd MMM", new CultureInfo("es-ES")), // Ej: "15 oct"
                Total = recentSales.Where(s => s.OrderDate.HasValue && s.OrderDate.Value.Date == date.Date).Sum(s => s.Total)
            }).ToList();

        return new DashboardStatsDTO
        {
            MonthlySales = monthlySales,
            TotalOrdersThisMonth = totalOrders,
            BestSellingDay = bestDayName != "Aún no hay datos" ? char.ToUpper(bestDayName[0]) + bestDayName.Substring(1) : bestDayName,
            TopProduct = topProduct != null ? $"{topProduct.Name} ({topProduct.TotalSold} unds)" : "Sin ventas",
            MostExpensiveProduct = mostExpensive != null ? $"{mostExpensive.Name} (${mostExpensive.PriceSale:N0})" : "Sin productos",
            LowStockProducts = lowStock,
            Last7DaysSales = last7DaysSales
        };
    }
}