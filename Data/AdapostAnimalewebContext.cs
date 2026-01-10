using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Data
{
    public class AdapostAnimalewebContext : DbContext
    {
        public AdapostAnimalewebContext (DbContextOptions<AdapostAnimalewebContext> options)
            : base(options)
        {
        }

        public DbSet<AdapostAnimale.web.Models.Animal> Animal { get; set; } = default!;
        public DbSet<AdapostAnimale.web.Models.Category> Category { get; set; } = default!;
        public DbSet<AdapostAnimale.web.Models.Breed> Breed { get; set; } = default!;
        public DbSet<AdapostAnimale.web.Models.Trait> Trait { get; set; } = default!;
        public DbSet<AdapostAnimale.web.Models.Member> Member { get; set; } = default!;
        public DbSet<AdapostAnimale.web.Models.Adoption> Adoption { get; set; } = default!;
    }
}
