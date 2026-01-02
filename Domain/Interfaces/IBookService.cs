namespace Domain;
public interface IBookService
{
    public void AddBook(Book book);
    public string UpdateBook(int BookId,string newtit);
    public string DeleteBook(int BookId);
    public void GetBook();
    public void GetById();  
    
}