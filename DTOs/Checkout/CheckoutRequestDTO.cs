namespace NitroLiquor.API.DTOs.Checkout
{
    // Objeto principal que recibe el controlador
    public class CheckoutRequestDTO
    {
        public List<CheckoutItemDTO> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int PaymentFormId { get; set; }
        public int ShippingMethodId { get; set; }
        public string AddressOption { get; set; } = null!;
        public int? SavedAddressId { get; set; }
        public CheckoutAddressDTO? NewAddressData { get; set; }
    }

    // Detalle de los productos
    public class CheckoutItemDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }
    }

    // Detalle de la nueva dirección (si aplica)
    public class CheckoutAddressDTO
    {
        public string? Document { get; set; }
        public string Name { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? CompanyName { get; set; }
        public string AddressLine1 { get; set; } = null!;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public string Country { get; set; } = "Colombia";
        public string? PostalCode { get; set; }
    }
}