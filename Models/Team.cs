using PhoneBookApp.Models;

namespace PhoneBookApp.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Contacts>? Contacts { get; set; }
    }
}
