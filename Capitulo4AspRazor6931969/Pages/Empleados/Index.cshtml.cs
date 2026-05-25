using Capitulo4AspRazor6931969.Data;
using Capitulo4AspRazor6931969.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Capitulo4AspRazor6931969.Pages.Empleados
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo4AspRazor6931969Context _context;

        public IndexModel(Capitulo4AspRazor6931969Context context)
        {
            _context = context;
        }

        public List<Empleado> Empleados { get; set; } = new List<Empleado>();

        public async Task OnGetAsync()
        {
            Empleados = await _context.Empleado.ToListAsync();
        }
    }
}
