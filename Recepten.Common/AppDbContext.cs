using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Recepten.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recepten.Common.Data;

public class AppDbContext : IdentityDbContext<AppUser> 
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
           base.OnModelCreating(builder);
    }
}
