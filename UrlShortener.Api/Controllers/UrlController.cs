using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UrlShortener.Api.Data;
using UrlShortener.Api.Data.Models;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IShorteningService _shorteningService;

        public UrlController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IShorteningService shorteningService)
        {
            _context = context;
            _userManager = userManager;
            _shorteningService = shorteningService;
        }

        private string GetShortUrl(string shortCode)
        {
            return $"{Request.Scheme}://{Request.Host}/r/{shortCode}";
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UrlResponseDto>>> GetUrls()
        {
            var urlsFromDb = await _context.Urls
                .OrderByDescending(u => u.CreatedDate)
                .Select(u => new
                {
                    u.Id,
                    u.LongUrl,
                    u.ShortCode,
                    u.CreatedById
                })
                .ToListAsync();

            var responseDtos = urlsFromDb
                .Select(u => new UrlResponseDto
                {
                    Id = u.Id,
                    LongUrl = u.LongUrl,
                    ShortCode = u.ShortCode,
                    ShortUrl = GetShortUrl(u.ShortCode),
                    CreatedById = u.CreatedById
                })
                .ToList();

            return Ok(responseDtos);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<UrlDetailsDto>> GetUrlDetails(int id)
        {
            var url = await _context.Urls
                .Include(u => u.CreatedBy)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (url == null)
            {
                return NotFound();
            }

            var detailsDto = new UrlDetailsDto
            {
                Id = url.Id,
                LongUrl = url.LongUrl,
                ShortCode = url.ShortCode,
                ShortUrl = GetShortUrl(url.ShortCode),
                CreatedDate = url.CreatedDate,
                CreatedByEmail = url.CreatedBy?.Email ?? "N/A"
            };

            return Ok(detailsDto);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<UrlResponseDto>> CreateShortUrl([FromBody] UrlCreateRequestDto createDto)
        {
            var existingUrl = await _context.Urls.FirstOrDefaultAsync(u => u.LongUrl == createDto.LongUrl);
            if (existingUrl != null)
            {
                return BadRequest("This URL has already been shortened.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var shortCode = await _shorteningService.GenerateUniqueShortCode();

            var newUrl = new ShortenedUrl
            {
                LongUrl = createDto.LongUrl,
                ShortCode = shortCode,
                CreatedDate = DateTime.UtcNow,
                CreatedById = userId
            };

            _context.Urls.Add(newUrl);
            await _context.SaveChangesAsync();

            var responseDto = new UrlResponseDto
            {
                Id = newUrl.Id,
                LongUrl = newUrl.LongUrl,
                ShortCode = newUrl.ShortCode,
                ShortUrl = GetShortUrl(newUrl.ShortCode),
                CreatedById = newUrl.CreatedById
            };

            return CreatedAtAction(nameof(GetUrlDetails), new { id = newUrl.Id }, responseDto);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUrl(int id)
        {
            var urlToDelete = await _context.Urls.FindAsync(id);
            if (urlToDelete == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && urlToDelete.CreatedById != currentUserId)
            {
                return Forbid();
            }

            _context.Urls.Remove(urlToDelete);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}