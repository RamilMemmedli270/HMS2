using HMS.BLL.Dtos;

namespace HMS.BLL.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<DepartmentDto> GetByIdAsync(int id);
        Task<IEnumerable<DepartmentDto>> GetAllAsync();
        Task<DepartmentDto> CreateAsync(DepartmentDto item);
        Task<DepartmentDto> UpdateAsync(DepartmentDto item);
        Task DeleteAsync(int id);
    }
}
