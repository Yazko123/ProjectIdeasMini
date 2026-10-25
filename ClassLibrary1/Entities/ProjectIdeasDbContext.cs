using Microsoft.EntityFrameworkCore;
using ProjectIdeasMini.Data.Entities;
using System.Collections.Generic;

namespace ProjectIdeasMini.Data
{
    public class ProjectIdeasDbContext : DbContext
    {
        public ProjectIdeasDbContext(DbContextOptions<ProjectIdeasDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProjectIdea> ProjectIdeas { get; set; } = null!;
    }
}