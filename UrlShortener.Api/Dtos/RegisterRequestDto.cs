using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Dtos
{
    public class RegisterRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}