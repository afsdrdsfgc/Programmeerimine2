namespace KooliProjekt.Application.Data
{
    public class Invoice
    {
        public int Id { get; set; }
        public string CarBrand { get; set; } = string.Empty;
        public string CarType { get; set; } = string.Empty;
        public string CarLicencePlate { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;

        public int RentingId { get; set; }
        public virtual Renting Renting { get; set; } = null!;

        public int RentingTotalPrice
        {
            get
            {
                if (Renting == null) return 0;

                int totalDays = (int)(Renting.EndDate - Renting.StartDate).TotalDays;
                if (totalDays <= 0) totalDays = 1;

                int distanceTraveled = Renting.KmEnd - Renting.KmBegining;

                return (totalDays * Renting.TimePrice) + (distanceTraveled * Renting.DistancePrice);
            }
        }
    }
}