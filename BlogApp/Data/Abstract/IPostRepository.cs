using BlogApp.Entity;

namespace BlogApp.Data.Abstract
{
    public interface IPostRepository
    {
        //Enumerable yerine IQueryable kullanmamızın sebebi, veritabanından çektiğimiz verileri 
        // filtreleyebilmek için.
        IQueryable<Post> Posts { get; }
        void CreatePost(Post post);
        void EditPost(Post post);
        void EditPost(Post post, int[] tagIds);
    }
}