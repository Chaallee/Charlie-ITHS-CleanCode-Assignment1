namespace CrmApp;

public interface INoteRepository
{
    List<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
}

public class InMemoryNoteRepository : INoteRepository
{
    public InMemoryNoteRepository(IEnumerable<Note> notes)
    {
    }

    public List<Note> GetAll() => throw new NotImplementedException();

    public void Add(Note note) => throw new NotImplementedException();

    public void Delete(int id) => throw new NotImplementedException();
}
