namespace HospitalNetworking.dto;

public class SectionDTO
{
    public long Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    public SectionDTO(long Id, string email, string password)
    {
        this.Id = Id;
        this.Email = email;
        this.Password = password;
    }

    public override string ToString()
    {
        return $"Email: {Email}";
    }
}