using System;
using System.Collections.Generic;
using System.Text;
using FashionConnectComponents;
using Microsoft.EntityFrameworkCore;

namespace FashionConnectDataLayer
{
    public class FashionAppDbContext : DbContext
    {
        public FashionAppDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        
    }
}
