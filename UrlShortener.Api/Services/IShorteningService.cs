namespace UrlShortener.Api.Services
{
    public interface IShorteningService
    {
        Task<string> GenerateUniqueShortCode();
    }
}