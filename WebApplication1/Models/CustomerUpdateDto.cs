namespace CustomersApi.Models;

public class CustomerUpdateDto
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime BirthDate { get; set; }
}