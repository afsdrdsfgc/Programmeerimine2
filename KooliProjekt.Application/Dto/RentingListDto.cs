using System;

namespace KooliProjekt.Application.Features.Renting
{
    public class RentingListDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CarLicencePlate { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public int CarId { get; set; }
    }
}