using Day08Lab.Models.DataModels;
using Microsoft.EntityFrameworkCore;

public class BookManagementContext : DbContext
{
    public BookManagementContext(DbContextOptions<BookManagementContext> options)
        : base(options)
    {
    }

    // Khai báo các thuộc tính biểu diễn các tập thực thể (DbSet tương ứng với bảng trong CSDL)
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
}
