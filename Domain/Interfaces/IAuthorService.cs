namespace Domain;
public interface IAuthorService
{
    public void AddAuthor(Author author);
    public string UpdateAuthor(int AuthorId,string newDes);
    public string DeleteAuthor(int AuthorId);
    public void GetAuthor();
}