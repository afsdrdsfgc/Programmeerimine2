using System;

namespace KooliProjekt.Application.Data
{
    public class Renting
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TimePrice { get; set; }
        public int KmBegining { get; set; }
        public int KmEnd { get; set; }
        public int DistancePrice { get; set; }
        public string CarLicencePlate { get; set; } = string.Empty;

        public int ClientId { get; set; }
        public virtual Client Client { get; set; } = null!;

        public int CarId { get; set; }
        public virtual Car Car { get; set; } = null!;

        public virtual Invoice? Invoice { get; set; }
    }
}