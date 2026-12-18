using CrmApp;

namespace CrmApp.Tests;

public class InMemoryNoteRepositoryTests
{
    private static InMemoryNoteRepository CreateRepository() => new(new[]
    {
        new Note { Id = 1, CustomerId = 1, Text = "Ring" },
        new Note { Id = 2, CustomerId = 2, Text = "Mejla" },
    });

    [Fact]
    public void GetAll_returns_notes_given_in_constructor()
    {
        var repository = CreateRepository();

        Assert.Equal(new[] { 1, 2 }, repository.GetAll().Select(n => n.Id));
    }

    [Fact]
    public void Add_stores_note()
    {
        var repository = CreateRepository();
        var note = new Note { Id = 3, CustomerId = 1, Text = "Boka möte" };

        repository.Add(note);

        Assert.Contains(note, repository.GetAll());
    }

    [Fact]
    public void Delete_removes_note()
    {
        var repository = CreateRepository();

        repository.Delete(1);

        Assert.DoesNotContain(repository.GetAll(), n => n.Id == 1);
    }

    [Fact]
    public void Two_repositories_do_not_share_notes()
    {
        var first = CreateRepository();
        var second = CreateRepository();

        first.Delete(1);

        Assert.Contains(second.GetAll(), n => n.Id == 1);
    }
}
