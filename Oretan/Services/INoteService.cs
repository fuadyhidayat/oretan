using Oretan.Models;

namespace Oretan.Services;

public interface INoteService
{
    Task<Note?> GetNoteAsync(string id);
    Task<Note> CreateOrUpdateNoteAsync(string id, string content);
    string GenerateNoteId();
}
