using HoangThaiDuong_2121050187_BaiThi.Models;
using Microsoft.EntityFrameworkCore;

namespace HoangThaiDuong_2121050187_BaiThi.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<StudentLanguageRecord> StudentLanguageRecords => Set<StudentLanguageRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentLanguageRecord>()
            .HasIndex(record => record.StudentCode)
            .IsUnique();
    }
}
