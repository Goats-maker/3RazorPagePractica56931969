using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo4AspRazor6931969.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public void OnGet()
        {
            NombreVisitante = "Jared";
        }
    }
}
