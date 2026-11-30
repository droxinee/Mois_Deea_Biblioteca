using Microsoft.EntityFrameworkCore;

public class Data_(DbContextOptions<Data_> options) : DbContext(options)
{
    public DbSet<Biblioteca.Models.Book> Book { get; set; } = default!;
}
