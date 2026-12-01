using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs
{
    public class RegistrationRequestDTOs
    {
        [Required]   //DataAnnotation
        public string UserName { get; set; } = string.Empty;
        [Required]   //DataAnnotation
        public string UserEmail { get; set; } = string.Empty;
        [Required]   //DataAnnotation
        public string Password { get; set; } = string.Empty;
        [Required]   //DataAnnotation
        [Compare("Password")]     //DataAnnotation
        public string Confirm {  get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
