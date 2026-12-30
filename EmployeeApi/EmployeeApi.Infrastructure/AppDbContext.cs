using EmployeeApi.Application;
using EmployeeApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IEmployeeStore
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<Employee>();
        employee.HasKey(x => x.Id);
        employee.Property(x => x.Fullname).HasMaxLength(200).IsRequired();
        employee.Property(x => x.Mobile).HasMaxLength(16).IsRequired();
    }

    public Task<Employee[]> ListAsync(CancellationToken ct)
        => Employees.AsNoTracking().OrderBy(e => e.Id).ToArrayAsync(ct);

    public Task<Employee?> FindAsync(int id, CancellationToken ct)
        => Employees.SingleOrDefaultAsync(e => e.Id == id, ct);

    void IEmployeeStore.Add(Employee employee) => Employees.Add(employee);
    void IEmployeeStore.Remove(Employee employee) => Employees.Remove(employee);
    public Task SaveAsync(CancellationToken ct) => SaveChangesAsync(ct);
}
