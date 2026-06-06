
using HMS.DAL.Entities;

namespace HMS.DAL.Repsoitories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<Department> GetByIdAsync(int id);
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department> CreateAsync(Department item);
        Task<Department> UpdateAsync(Department item);
        Task DeleteAsync(int id);
    }
}
