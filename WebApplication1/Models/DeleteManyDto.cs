namespace CustomersApi.Models;

public class DeleteManyDto
{
    public int[] Ids { get; set; } = Array.Empty<int>();
}