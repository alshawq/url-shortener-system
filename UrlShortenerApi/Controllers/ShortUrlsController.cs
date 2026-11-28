
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortenerApi.Data;
using UrlShortenerApi.Dtos;
using UrlShortenerApi.Models;

namespace UrlShortenerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShortUrlsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShortUrlsController(AppDbContext context)
        {
            _context = context;
        }

        private string BuildShortUrl(string shortCode)
        {
            return $"{Request.Scheme}://{Request.Host}/go/{shortCode}";
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAll()
        {
            var urls = await _context.ShortUrls.ToListAsync();

            var result = urls.Select(x => new
            {
                x.Id,
                x.OriginalUrl,
                x.ShortCode,
                ShortUrl = BuildShortUrl(x.ShortCode),
                x.CreatedAt,
                x.ClickCount
            });

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<object>> Create(
            CreateShortUrlRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.OriginalUrl))
            {
                return BadRequest("الرابط مطلوب");
            }

            var originalUrl = request.OriginalUrl.Trim();

            if (!Uri.TryCreate(
                    originalUrl,
                    UriKind.Absolute,
                    out var parsedUrl) ||
                (parsedUrl.Scheme != Uri.UriSchemeHttp &&
                 parsedUrl.Scheme != Uri.UriSchemeHttps))
            {
                return BadRequest(
                    "يجب إدخال رابط صحيح يبدأ بـ http:// أو https://");
            }

            var existing = await _context.ShortUrls
                .FirstOrDefaultAsync(
                    x => x.OriginalUrl == originalUrl);

            if (existing != null)
            {
                return Ok(new
                {
                    existing.Id,
                    existing.OriginalUrl,
                    existing.ShortCode,
                    ShortUrl = BuildShortUrl(existing.ShortCode),
                    existing.CreatedAt,
                    existing.ClickCount
                });
            }

            string shortCode;

            do
            {
                shortCode = Guid.NewGuid()
                    .ToString("N")
                    .Substring(0, 6);
            }
            while (await _context.ShortUrls
                .AnyAsync(x => x.ShortCode == shortCode));

            var shortUrl = new ShortUrl
            {
                OriginalUrl = originalUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0
            };

            _context.ShortUrls.Add(shortUrl);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                shortUrl.Id,
                shortUrl.OriginalUrl,
                shortUrl.ShortCode,
                ShortUrl = BuildShortUrl(shortUrl.ShortCode),
                shortUrl.CreatedAt,
                shortUrl.ClickCount
            });
        }
    }
}
