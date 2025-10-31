using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;
using System.Threading.Tasks;

namespace UrlShortener.Api.Pages
{
    // Ця сторінка вимагає логіну для POST-запиту
    public class AboutModel : PageModel
    {
        // Шлях до нашого файлу
        private readonly string _filePath = "about.txt";

        // [BindProperty] зв'язує це поле з <textarea> на сторінці
        [BindProperty]
        public string Description { get; set; }

        // Цей метод спрацьовує, коли сторінка завантажується (GET)
        public async Task OnGetAsync()
        {
            // Читаємо опис з файлу
            if (System.IO.File.Exists(_filePath))
            {
                Description = await System.IO.File.ReadAllTextAsync(_filePath);
            }
            else
            {
                Description = "No description set.";
            }
        }

        // Цей метод спрацьовує, коли адмін натискає "Save" (POST)
        public async Task<IActionResult> OnPostAsync()
        {
            // Перевіряємо, чи це Адмін
            if (!User.IsInRole("Admin"))
            {
                return Forbid(); // 403 Forbidden
            }

            // Зберігаємо новий опис у файл
            await System.IO.File.WriteAllTextAsync(_filePath, Description);

            // Перезавантажуємо сторінку
            return RedirectToPage();
        }
    }
}