using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Capitulo4AspRazor6931969.Data;
using Capitulo4AspRazor6931969.Models;

namespace Capitulo4AspRazor6931969.Pages
{
    public class CrearEmpleadosModel : PageModel
    {
        private readonly Capitulo4AspRazor6931969.Data.Capitulo4AspRazor6931969Context _context;

        public CrearEmpleadosModel(Capitulo4AspRazor6931969.Data.Capitulo4AspRazor6931969Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Empleado Empleado { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Empleado.Add(Empleado);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Empleados/Index");
        }
    }
}
