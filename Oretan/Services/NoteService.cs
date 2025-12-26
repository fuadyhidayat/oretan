using Microsoft.EntityFrameworkCore;
using Oretan.Data;
using Oretan.Models;
using System.Text.Json;

namespace Oretan.Services;

public class NoteService : INoteService
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public NoteService(ApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<Note?> GetNoteAsync(string id)
    {
        // Try to get from cache first
        var cachedNote = await _cacheService.GetAsync($"note:{id}");
        if (cachedNote != null)
        {
            return JsonSerializer.Deserialize<Note>(cachedNote);
        }

        // If not in cache, get from database
        var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);
        
        // Cache the note for future requests
        if (note != null)
        {
            await _cacheService.SetAsync($"note:{id}", JsonSerializer.Serialize(note), TimeSpan.FromMinutes(30));
        }

        return note;
    }

    public async Task<Note> CreateOrUpdateNoteAsync(string id, string content)
    {
        var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);

        if (note == null)
        {
            // Create new note
            note = new Note
            {
                Id = id,
                Content = content,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Notes.Add(note);
        }
        else
        {
            // Update existing note
            note.Content = content;
            note.UpdatedAt = DateTime.UtcNow;
            _context.Notes.Update(note);
        }

        await _context.SaveChangesAsync();

        // Update cache
        await _cacheService.SetAsync($"note:{id}", JsonSerializer.Serialize(note), TimeSpan.FromMinutes(30));

        return note;
    }

    public string GenerateNoteId()
    {
        // Generate a random URL-friendly ID (similar to notepad.cc style)
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        var id = new string(Enumerable.Repeat(chars, 8)
            .Select(s => s[random.Next(s.Length)]).ToArray());
        
        return id;
    }
}
