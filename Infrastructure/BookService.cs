
using System.Security.Cryptography.X509Certificates;
using Domain.Models;
namespace Infrastructure.Services;
public class BookService(ApplicationDBContext context)
{
    public void AddBook(Book book)
    {
        string query = "insert into Book(Name,Pages,PublishedYear) values('@name,@pages,@publishedYear')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{title=book.title, pages=book.pages,publishedYear=book.publishedYear});
    }
    public void UpdateBook(int BookId,string? newtit)
    {
        string query = "update Genre set name @title where id=@id";
        using var conn = ContextBoundObject.Connection();
        conn.Open();
        var res = conn.Execute(query,new{title = newntit,id=GenreId});
        return res==0?"Book was updates successfully" : "Couldn't update Book";
    }
    public void DeleteBook(int BookId)
    {
     string query = $"delete from Book where id={BookId}";
     conn.Open();
     using var cmd = new NpgsqlCommand(query, conn);
     var res = cmd.ExecuteNonQuery();
    return res == 0 ? "Can not delete Book" : "Deleted successfully!";   
    }
    public void GetBook()
    {
        var query = "select * from Book";
        conn.Open();
        using var cmd = new  NpgsqlCommand(query, conn);
        var result =cmd.ExecuteReader();
        while (result.Read());
        {
            System.Console.WriteLine($"{result["id"]}---{result["Name"]}");
        }
    }
}