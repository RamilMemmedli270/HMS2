using HMS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.DAL.Repsoitories.Interfaces
{
    public interface IHospitalRepository
    {
        // Creat CRUD operations for Hospital entity
            Task<Hospital> GetByIdAsync(int id);
        Task<IEnumerable<Hospital>> GetAllAsync();
        Task<Hospital> CreateAsync(Hospital hospital);
        Task<Hospital> UpdateAsync(Hospital hospital);
        Task DeleteAsync(int id);

    }
}
