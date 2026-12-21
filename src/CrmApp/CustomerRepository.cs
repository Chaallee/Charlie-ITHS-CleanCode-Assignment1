namespace CrmApp;

public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);
    void Delete(int id);
}

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;
    private int _nextId;

    public InMemoryCustomerRepository(IEnumerable<Customer> customers)
    {
        _customers = customers.ToList();
        _nextId = _customers.Count == 0 ? 1 : _customers.Max(c => c.Id) + 1;
    }

    public List<Customer> GetAll() => _customers;

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    // Räknaren går bara uppåt, så ett id återanvänds aldrig, inte ens efter radering. Som en identitetskolumn i en databas.
    public void Add(Customer customer)
    {
        customer.Id = _nextId++;
        _customers.Add(customer);
    }

    public void Delete(int id) => _customers.RemoveAll(c => c.Id == id);
}
