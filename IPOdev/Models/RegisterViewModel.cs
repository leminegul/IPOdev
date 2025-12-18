using System.ComponentModel.DataAnnotations;

namespace IPOdev.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "E-posta Alanının Doldurulması Zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; }
    }
}
