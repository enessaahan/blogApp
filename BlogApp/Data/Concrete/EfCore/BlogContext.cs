using BlogApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Data.Concrete.EfCore
{
    //Dbcontext veritabanıyla olan bağlantıyı yönetir.
    //Sorguları sqle çevirir.
    //Yaptığımız değişiklikleri kaydeder.
    public class BlogContext:DbContext
    {   
        //Sqlin nereye yazılacağı vs. hakkında bilgi verir.
        public BlogContext(DbContextOptions<BlogContext> options): base(options) 
        {

        }
        public DbSet<Post> Posts =>  Set<Post>();
        public DbSet<Comment> Comments =>  Set<Comment>();
        public DbSet<Tag> Tags =>  Set<Tag>();
        public DbSet<User> Users =>  Set<User>();
    }
}