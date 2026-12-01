using StudySpace.Models;

namespace StudySpace.Interfaces;

public interface INoteRepository : IRepository<StudyNote>
{
    Task<IEnumerable<StudyNote>> GetAllAsync(string userId, string search, string category);
    Task<IEnumerable<string>> GetCategoriesAsync(string userId);
    Task<int> CountAsync(string userId);
}
