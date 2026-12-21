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
    private int _nextId;

    public InMemoryNoteRepository(IEnumerable<Note> notes)
    {
        _notes = notes.ToList();
        _nextId = _notes.Count == 0 ? 1 : _notes.Max(n => n.Id) + 1;
    }

    public List<Note> GetAll() => _notes;

    public void Add(Note note)
    {
        note.Id = _nextId++;
        _notes.Add(note);
    }

    public void Delete(int id) => _notes.RemoveAll(n => n.Id == id);
}
