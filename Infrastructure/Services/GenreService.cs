
using System.Security.Cryptography.X509Certificates;
using Domain.Models;
namespace Infrastructure.Services;
public class GenreService(ApplicationDBContext context)
{
    public void AddGenre(Genre genre)
    {
        string query = "insert into Genre(Title,Page,PublishYear) values('@title,')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name=genre.Name});
    }
    public void UpdateGenre(int GenreId,string? newname)
    {
        string query = "update Genre set name @name where id=@id";
        using var conn = ContextBoundObject.Connection();
        conn.Open();
        var res = conn.Execute(query,new{name = newname,id=GenreId});
        return res==0?"Genre was updates successfully" : "Couldn't update Genre";
    }
    public void DeleteGenre(int GenreId)
    {
     string query = $"delete from Genre where id={GenreId}";
     conn.Open();
     using var cmd = new NpgsqlCommand(query, conn);
     var res = cmd.ExecuteNonQuery();
    return res == 0 ? "Can not delete Genre" : "Deleted successfully!";   
    }
        public void GetGenre()
    {
        var query = "select * from Genre";
        conn.Open();
        using var cmd = new  NpgsqlCommand(query, conn);
        var result =cmd.ExecuteReader();
        while (result.Read());
        {
            System.Console.WriteLine($"{result["id"]}---{result["Name"]}");
        }
    }
}