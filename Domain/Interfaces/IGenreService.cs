namespace Domain;
public interface IGenreService
{
    public void AddGenre(Genre genre);
    public string UpdateGenre(int GenreId,string newname);
    public string DeleteGenre(int GenreId);
    public void GetAuthor();
}