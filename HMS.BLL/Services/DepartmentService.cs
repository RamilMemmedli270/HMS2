using AutoMapper;
using HMS.BLL.Dtos;
using HMS.BLL.Services.Interfaces;
using HMS.DAL.Entities;
using HMS.DAL.Repsoitories.Interfaces;

namespace HMS.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        public async Task<DepartmentDto> CreateAsync(DepartmentDto item)
        {
            var itemEntity = _mapper.Map<Department>(item);
            var createdEntity = await _departmentRepository.CreateAsync(itemEntity);
            return _mapper.Map<DepartmentDto>(createdEntity);
        }

        public async Task DeleteAsync(int id)
        {
            var existingDepartment = await _departmentRepository.GetByIdAsync(id);
            if (existingDepartment != null)
            {
                await _departmentRepository.DeleteAsync(id);
            }

        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var items = await _departmentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DepartmentDto>>(items);

        }

        public async Task<DepartmentDto> GetByIdAsync(int id)
        {
            var item = await _departmentRepository.GetByIdAsync(id);
            return _mapper.Map<DepartmentDto>(item);
        }

        public async Task<DepartmentDto> UpdateAsync(DepartmentDto item)
        {
            var itemEntity = _mapper.Map<Department>(item);
            var updatedEntity = await _departmentRepository.UpdateAsync(itemEntity);
            return _mapper.Map<DepartmentDto>(updatedEntity);
        }
    }
}
