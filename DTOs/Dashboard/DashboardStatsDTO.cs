public class LowStockItemDTO
{
    public string Name { get; set; } = string.Empty;
    public int Stock { get; set; }
}

public class DailySaleDTO
{
    public string Date { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class DashboardStatsDTO
{
    public decimal MonthlySales { get; set; }
    public int TotalOrdersThisMonth { get; set; }
    public string BestSellingDay { get; set; } = string.Empty;
    public string TopProduct { get; set; } = string.Empty;
    public string MostExpensiveProduct { get; set; } = string.Empty;

    // NUEVAS PROPIEDADES
    public List<DailySaleDTO> Last7DaysSales { get; set; } = new List<DailySaleDTO>();
    public List<LowStockItemDTO> LowStockProducts { get; set; } = new List<LowStockItemDTO>();
}