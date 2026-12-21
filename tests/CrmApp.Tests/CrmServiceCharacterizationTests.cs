using CrmApp;

namespace CrmApp.Tests;

public class CrmServiceCharacterizationTests
{
    private readonly CrmService _svc;

    public CrmServiceCharacterizationTests()
    {
        var customers = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 100 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", Status = "Active", DealValue = 300 },
            new Customer { Id = 3, Name = "Cecilia Påhitt", Email = "cecilia@example.test", Company = "Påhitt & Co", Type = "Premium", Status = "Lead", DealValue = 50 },
        });
        var notes = new InMemoryNoteRepository(new List<Note>
        {
            new Note { Id = 1, CustomerId = 1, Text = "Ring" },
            new Note { Id = 2, CustomerId = 3, Text = "Mejla" },
        });
        _svc = new CrmService(customers, notes);
    }

    [Fact]
    public void Add_gives_id_one_higher_than_the_highest_id()
    {
        var customer = new Customer { Name = "David", Email = "david@example.test" };

        _svc.Add(customer);

        Assert.Equal(4, customer.Id);
    }

    [Fact]
    public void Add_throws_when_email_already_exists()
    {
        var duplicate = new Customer { Name = "Annan Anna", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Add(duplicate));
    }

    [Fact]
    public void Add_accepts_negative_deal_value()
    {
        _svc.Add(new Customer { Name = "David", Email = "david@example.test", DealValue = -500 });

        Assert.Equal(-500, _svc.GetById(4)!.DealValue);
    }

    [Fact]
    public void Delete_removes_customer()
    {
        _svc.Delete(1);

        Assert.Null(_svc.GetById(1));
    }

    [Fact]
    public void Archive_sets_status_to_arkiverad()
    {
        Assert.True(_svc.Archive(1));

        Assert.Equal("Arkiverad", _svc.GetById(1)!.Status);
    }

    [Fact]
    public void Archive_refuses_premium_customer_class()
    {
        Assert.False(_svc.Archive(2));

        Assert.Equal("Active", _svc.GetById(2)!.Status);
    }

    [Fact]
    public void Archive_refuses_premium_type_even_when_not_premium_class()
    {
        Assert.False(_svc.Archive(3));

        Assert.Equal("Lead", _svc.GetById(3)!.Status);
    }

    [Fact]
    public void Search_finds_customer_by_part_of_name()
    {
        var result = _svc.Search("Cecilia");

        Assert.Equal(3, Assert.Single(result).Id);
    }

    [Fact]
    public void Total_value_is_sum_of_every_customer()
    {
        Assert.Equal(450, _svc.GetTotalValue(), precision: 2);
    }

    [Fact]
    public void Stats_shows_count_and_average_per_status()
    {
        Assert.Equal("Active: 2 st, snitt 200\nLead: 1 st, snitt 50\n", _svc.Stats());
    }

    [Fact]
    public void AddNote_gives_id_one_higher_than_the_highest_id()
    {
        var note = new Note { CustomerId = 2, Text = "Ny" };

        _svc.AddNote(note);

        Assert.Equal(3, note.Id);
    }

    [Fact]
    public void AddNote_after_delete_gives_every_note_a_unique_id()
    {
        _svc.DeleteNote(1);
        _svc.AddNote(new Note { CustomerId = 2, Text = "Ny" });

        var ids = _svc.GetNotes().Select(n => n.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void DeleteNote_removes_note()
    {
        _svc.DeleteNote(1);

        Assert.DoesNotContain(_svc.GetNotes(), n => n.Id == 1);
    }
}
