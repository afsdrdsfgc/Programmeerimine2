namespace KooliProjekt.Application.Features.Car
{
    public class CarListDto
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool Reserved { get; set; }
        public string LicencePlate { get; set; } = string.Empty;
    }
}