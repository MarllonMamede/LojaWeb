using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LojaWebMVC.Models;

namespace LojaWebMVC.Data
{
    public class LojaWebMVCContext : DbContext
    {
        public LojaWebMVCContext (DbContextOptions<LojaWebMVCContext> options)
            : base(options)
        {
        }

        public DbSet<LojaWebMVC.Models.Department> Department { get; set; } = default!;
    }
}
