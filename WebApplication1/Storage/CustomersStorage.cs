using CustomersApi.Models;

namespace CustomersApi.Storage;

public class CustomersStorage
{
    private readonly object _lock = new();
    private readonly List<Customer> _customers = new();
    private int _nextId = 1;

    public CustomersStorage()
    {
        _customers.AddRange(new[]
        {
            new Customer { Id = _nextId++, Name = "Anna",  Email = "anna@mail.com",  BirthDate = new DateTime(2003, 5, 10) },
            new Customer { Id = _nextId++, Name = "Bohdan",Email = "bohdan@mail.com",BirthDate = new DateTime(1998, 1, 20) },
            new Customer { Id = _nextId++, Name = "Ira",   Email = "ira@mail.com",   BirthDate = new DateTime(2001, 9, 2) },
            new Customer { Id = _nextId++, Name = "Anna",  Email = "anna2@mail.com", BirthDate = new DateTime(2005, 3, 15) },
        });
    }

    public List<Customer> GetAll()
    {
        lock (_lock) return _customers.Select(Clone).ToList();
    }

    public Customer? GetById(int id)
    {
        lock (_lock)
        {
            var c = _customers.FirstOrDefault(x => x.Id == id);
            return c is null ? null : Clone(c);
        }
    }

    public Customer Add(Customer customer)
    {
        lock (_lock)
        {
            customer.Id = _nextId++;
            _customers.Add(Clone(customer));
            return Clone(customer);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var idx = _customers.FindIndex(x => x.Id == id);
            if (idx < 0) return false;
            _customers.RemoveAt(idx);
            return true;
        }
    }

    public (int deleted, int[] notFound) DeleteMany(int[] ids)
    {
        lock (_lock)
        {
            var notFound = new List<int>();
            int deleted = 0;

            foreach (var id in ids.Distinct())
            {
                var idx = _customers.FindIndex(x => x.Id == id);
                if (idx < 0) notFound.Add(id);
                else
                {
                    _customers.RemoveAt(idx);
                    deleted++;
                }
            }

            return (deleted, notFound.ToArray());
        }
    }

    public bool Update(int id, Customer updated)
    {
        lock (_lock)
        {
            var existing = _customers.FirstOrDefault(x => x.Id == id);
            if (existing is null) return false;

            existing.Name = updated.Name;
            existing.Email = updated.Email;
            existing.BirthDate = updated.BirthDate;
            return true;
        }
    }

    public bool UpdateBirthYear(int id, int birthYear)
    {
        lock (_lock)
        {
            var existing = _customers.FirstOrDefault(x => x.Id == id);
            if (existing is null) return false;

            var bd = existing.BirthDate;
            var day = Math.Min(DateTime.DaysInMonth(birthYear, bd.Month), bd.Day);
            existing.BirthDate = new DateTime(birthYear, bd.Month, day);
            return true;
        }
    }

    private static Customer Clone(Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Email = c.Email,
        BirthDate = c.BirthDate
    };
}