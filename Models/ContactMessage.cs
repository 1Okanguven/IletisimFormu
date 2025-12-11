using System.ComponentModel.DataAnnotations;

namespace IletisimFormu.Models
{
    public class ContactMessage
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Display(Name = "Telefon")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lütfen bir departman seçiniz.")]
        [Display(Name = "Departman")]
        public string Department { get; set; }

        [Required(ErrorMessage = "Konu zorunludur.")]
        [Display(Name = "Konu")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Mesaj zorunludur.")]
        [Display(Name = "Mesaj")]
        public string MessageBody { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}