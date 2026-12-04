using System;

namespace KooliProjekt.Application.Features.Renting
{
    public class RentingDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TimePrice { get; set; }
        public int KmBegining { get; set; }
        public int KmEnd { get; set; }
        public decimal DistancePrice { get; set; }
        public string CarLicencePlate { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public int CarId { get; set; }
    }
}