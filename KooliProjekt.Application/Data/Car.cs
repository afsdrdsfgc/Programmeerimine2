using System.Collections.Generic;

namespace KooliProjekt.Application.Data
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool Reserved { get; set; }
        public string LicencePlate { get; set; } = string.Empty;

        public virtual ICollection<Renting> Rentings { get; set; } = new List<Renting>();
    }
}