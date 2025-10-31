namespace UrlShortener.Api.Dtos
{
    public class UrlResponseDto
    {
        public int Id { get; set; }
        public string LongUrl { get; set; }
        public string ShortUrl { get; set; }
        public string ShortCode { get; set; }
        public string CreatedById { get; set; }
    }
}