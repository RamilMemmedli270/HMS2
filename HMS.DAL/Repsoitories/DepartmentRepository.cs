using HMS.DAL.Data;
using HMS.DAL.Entities;
using HMS.DAL.Repsoitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMS.DAL.Repsoitories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly HMSDbContext _context;

        public DepartmentRepository(HMSDbContext context)
        {
            _context = context;
        }

        public async Task<Department> CreateAsync(Department item)
        {
            await _context.Departments.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            var items = await _context.Departments
                .Include(d => d.Hospital)
                .ToListAsync();

            return items;
        }

        public async Task<Department> GetByIdAsync(int id)
        {
            var item = await _context.Departments.FindAsync(id);
            return item;
        }

        public async Task<Department> UpdateAsync(Department item)
        {
            var existingDepartment = await _context.Departments.FindAsync(item.Id);
            if (existingDepartment == null)
            {
                return null;
            }
            existingDepartment.Name = item.Name;
            existingDepartment.Description = item.Description;
            existingDepartment.HospitalId = item.HospitalId;

            _context.Departments.Update(existingDepartment);
            await _context.SaveChangesAsync();
            return existingDepartment;

        }
    }
}
