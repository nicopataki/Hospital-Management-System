namespace HospitalModel;

public class Section : Entity<long>
{
    public string Email { get; set; }
    public string Password { get; set; }

    public Section() { }

    public Section(string email, string password)
    {
        this.Email = email;
        this.Password = password;
    }

    public override string ToString()
    {
        return $"Email: {Email}";
    }
}