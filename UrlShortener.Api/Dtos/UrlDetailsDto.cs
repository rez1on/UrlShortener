namespace UrlShortener.Api.Dtos
{
    public class UrlDetailsDto
    {
        public int Id { get; set; }
        public string LongUrl { get; set; }
        public string ShortUrl { get; set; }
        public string ShortCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedByEmail { get; set; }
    }
}