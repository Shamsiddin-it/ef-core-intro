public class User
{
    public int Id {get; set;}
    public string Username {get; set;}=null!;
    public int Age {get; set;}
    public DateTime CreatedAt {get; set;}=DateTime.UtcNow;
}