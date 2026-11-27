using System.Collections.Generic;

namespace KooliProjekt.Application.Data
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsCurentlyRenting { get; set; }
        public bool LogedIn { get; set; }
        public virtual ICollection<Renting> Rentings { get; set; } = new List<Renting>();


    }
}