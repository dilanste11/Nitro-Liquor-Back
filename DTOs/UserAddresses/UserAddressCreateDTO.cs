namespace NitroLiquor.API.DTOs.UserAddresses
{
    public class UserAddressCreateDTO
    {
        public int UserId { get; set; } // A quién le pertenece esta dirección
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        public string? CompanyName { get; set; }
        public string? Document { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Type { get; set; } // Ej: 'SHIPPING', 'BILLING'
    }
}