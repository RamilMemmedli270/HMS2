using HMS.DAL.Entities;
using HMS.DAL.Repsoitories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HMS.DAL.Repsoitories
{
    public class DepartmentRepository2 : IDepartmentRepository
    {

        public async Task<Department> CreateAsync(Department item)
        {
            var filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "departments.json");

            List<Department> departments = new();

            if (File.Exists(filePath))
            {
                var json = await File.ReadAllTextAsync(filePath);

                departments = System.Text.Json.JsonSerializer
                    .Deserialize<List<Department>>(json)
                    ?? new List<Department>();
            }

            // Add the new department
            departments.Add(item);

            // Save back to file
            var updatedJson = System.Text.Json.JsonSerializer.Serialize(
                departments,
                new JsonSerializerOptions { WriteIndented = true });

            await File.WriteAllTextAsync(filePath, updatedJson);

            return item;
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            var filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "departments.json");
            if (!File.Exists(filePath))
            {
                return new List<Department>();
            }
            var json = await File.ReadAllTextAsync(filePath);
            var departments = System.Text.Json.JsonSerializer
                .Deserialize<List<Department>>(json)
                ?? new List<Department>();
            return departments;


        }

        public Task<Department> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Department> UpdateAsync(Department item)
        {
            throw new NotImplementedException();
        }
    }
}
