namespace CustomersApi.Models;

public class CustomerCreateDto
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime BirthDate { get; set; }
}