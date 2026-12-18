namespace CrmApp;

public interface INoteRepository
{
    List<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
}

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes;

    public InMemoryNoteRepository(IEnumerable<Note> notes)
    {
        _notes = notes.ToList();
    }

    public List<Note> GetAll() => _notes;

    public void Add(Note note) => _notes.Add(note);

    public void Delete(int id) => _notes.RemoveAll(n => n.Id == id);
}
