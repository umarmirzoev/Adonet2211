namespace Infrastructure.Data;

public class AplicationDBContext
{
   
    public readonly string connString = "Host=localhost;Port=5432;Database=adonet;Username=postgres;Password=1234";

    public NpgSqlConnection Connection () => new NpgSqlConnection(connString);
}