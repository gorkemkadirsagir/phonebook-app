using PhoneBookApp.Models;

namespace PhoneBookApp.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Her ekipte birden fazla kişi olabilir
        public ICollection<Contacts>? Contacts { get; set; }
    }
}
