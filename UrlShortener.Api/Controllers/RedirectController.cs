using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;

namespace UrlShortener.Api.Controllers
{
    [ApiController]
    [Route("/r/")]
    public class RedirectController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RedirectController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> HandleRedirect(string shortCode)
        {
            var url = await _context.Urls
                .FirstOrDefaultAsync(u => u.ShortCode == shortCode);

            if (url != null)
            {
                return Redirect(url.LongUrl);
            }

            return NotFound("URL not found");
        }
    }
}