using System;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class DatabaseContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<DbEntity> Entities { get; set; }
}
