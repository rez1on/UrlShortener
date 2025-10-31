using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;

namespace UrlShortener.Api.Services
{
    public class ShorteningService : IShorteningService
    {
        private readonly ApplicationDbContext _context;

        public ShorteningService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateUniqueShortCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            const int codeLength = 6;

            while (true)
            {
                var code = new string(Enumerable.Repeat(chars, codeLength)
                    .Select(s => s[random.Next(s.Length)]).ToArray());

                var codeExists = await _context.Urls.AnyAsync(u => u.ShortCode == code);

                if (!codeExists)
                {
                    return code;
                }
            }
        }
    }
}