using Capitulo4AspRazor6931969.Data;
using Capitulo4AspRazor6931969.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Capitulo4AspRazor6931969.Pages.Oficinas
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo4AspRazor6931969Context _context;

        public IndexModel(Capitulo4AspRazor6931969Context context)
        {
            _context = context;
        }

        public List<Oficina> Oficinas { get; set; } = new List<Oficina>();

        public async Task OnGetAsync()
        {
            Oficinas = await _context.Oficina.ToListAsync();
        }
    }
}
