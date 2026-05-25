using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Capitulo4AspRazor6931969.Models;

namespace Capitulo4AspRazor6931969.Data
{
    public class Capitulo4AspRazor6931969Context : DbContext
    {
        public Capitulo4AspRazor6931969Context(DbContextOptions<Capitulo4AspRazor6931969Context> options)
            : base(options)
        {
        }

        public DbSet<Capitulo4AspRazor6931969.Models.Empleado> Empleado { get; set; } = default!;
        public DbSet<Capitulo4AspRazor6931969.Models.Oficina> Oficina { get; set; } = default!;

    }
}
