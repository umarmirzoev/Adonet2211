using System.Security.Cryptography.X509Certificates;
using Domain;
using npgsql;
using dapper;
namespace Infrastructure;
public class AuthorService(ApplicationDBContext context) 
{
    public void AddAuthor(Author author)
    {
        string query = "insert into Authors(fullname,description,birthYear ) values('@name,@des,@br')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name=author.fullname, des=author.Description,br=author.BirthYear});
    }
    public void UpdateAuthor(int AuthorId,string? newDes)
    {
        string query = "update Author set description @des where id=@id";
        using var conn = ContextBoundObject.Connection();
        conn.Open();
        var res = conn.Execute(query,new{des = newDes,id=AuthorId});
        return res==0?"author was updates successfully" : "Couldn't update author";
    }
    public void DeleteAuthor(int AuthorId)
    {
     string query = $"delete from Author where id={AuthorId}";
     conn.Open();
     using var cmd = new NpgsqlCommand(query, conn);
     var res = cmd.ExecuteNonQuery();
    return res == 0 ? "Can not delete Author" : "Deleted successfully!";   
    }
    public void GetAuthor()
    {
        var query = "select * from Author";
        conn.Open();
        using var cmd = new  NpgsqlCommand(query, conn);
        var result =cmd.ExecuteReader();
        while (result.Read());
        {
            System.Console.WriteLine($"{result["id"]}---{result["Fullname"]}");
        }
    }
}