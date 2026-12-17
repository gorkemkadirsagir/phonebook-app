using System.ComponentModel.DataAnnotations;

namespace PhoneBookApp.Models
{
    public class Contacts
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz")]
        public string? Email { get; set; }
        // Yeni ilişki: her kişi bir ekibe ait olabilir
        public int? TeamId { get; set; }
        public Team? Team { get; set; }
    }
}
