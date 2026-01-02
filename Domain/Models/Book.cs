namespace Domain;
public class Book : BaseEntity
{
    public int Id {get;set;}
    public string Title  {get;set;}
    public int Pages{get;set;}
    public int PublishedYear {get;set;}
}