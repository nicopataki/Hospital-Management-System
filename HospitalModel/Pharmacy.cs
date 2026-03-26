namespace HospitalModel;

public class Pharmacy : Entity<long>
{
    public string Email { get; set; }
    public string Password { get; set; }

    public Pharmacy() { }

    public Pharmacy(string email, string password)
    {
        this.Email = email;
        this.Password = password;
    }

    public override string ToString()
    {
        return $"Email: {Email}";
    }
}