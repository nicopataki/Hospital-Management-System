namespace HospitalModel;

public class Admin : Entity<long>
{
    public string Email { get; set; }
    public string Password { get; set; }

    public Admin() { }

    public Admin(string email, string password)
    {
        this.Email = email;
        this.Password = password;
    }

    public override string ToString()
    {
        return $"Email: {Email}";
    }
}