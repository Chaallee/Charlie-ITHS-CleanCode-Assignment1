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
    public InMemoryCustomerRepository(IEnumerable<Customer> customers)
    {
    }

    public List<Customer> GetAll() => throw new NotImplementedException();

    public Customer? GetById(int id) => throw new NotImplementedException();

    public void Add(Customer customer) => throw new NotImplementedException();

    public void Delete(int id) => throw new NotImplementedException();
}
