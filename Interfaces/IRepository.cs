namespace StudySpace.Interfaces;

/// <summary>Generic CRUD contract shared by every repository. All methods are scoped to the owner (userId).</summary>
public interface IRepository<T> where T : class
{
    Task<T> GetByIdAsync(int id, string userId);
    Task<IEnumerable<T>> GetAllAsync(string userId);
    Task<int> AddAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id, string userId);
}
