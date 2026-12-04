namespace KooliProjekt.Application.Features.Invoice
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public string CarBrand { get; set; } = string.Empty;
        public string CarType { get; set; } = string.Empty;
        public string CarLicencePlate { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public int RentingId { get; set; }
    }
}