using BlogApp.Entity;

//Interface kodlarımız abstract klasöründe bulunuyor. 
// Interface ile repository arasındaki bağı kuruyoruz. 


namespace BlogApp.Data.Abstract
{
    public interface ICommentRepository
    {
        IQueryable<Comment> Comments { get; }
        void CreateComment(Comment comment);
    }
}