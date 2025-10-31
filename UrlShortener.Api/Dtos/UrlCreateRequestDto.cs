using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Dtos
{
    public class UrlCreateRequestDto
    {
        [Required]
        [Url]
        public string LongUrl { get; set; }
    }
}