namespace Domain;
public class Author : BaseEntity
{

    public int Id{get;set;}
    public string Fullname {get;set;}
    public int BirthYear{get;set;}
    public string Description{get;set;}
}