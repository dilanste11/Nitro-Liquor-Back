namespace NitroLiquor.API.DTOs.Sales
{
    public class EcommerceOrderCreateDTO
    {
        public int BuyerId { get; set; } // En eCommerce es obligatorio
        public int PaymentFormId { get; set; }
        public int ShippingMethodId { get; set; } // Obligatorio para enviar el producto
        public string? Note { get; set; }
        public int SelectedUserAddressId { get; set; }
        public List<SaleDetailCreateDTO> Details { get; set; } = new List<SaleDetailCreateDTO>();
    }
}