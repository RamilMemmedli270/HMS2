using HMS.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.BLL.Services.Interfaces
{
    public interface IHospitalService
    {
            Task<HospitalDto> GetByIdAsync(int id);
            Task<IEnumerable<HospitalDto>> GetAllAsync();
            Task<HospitalDto> CreateAsync(HospitalDto hospitalDto);
            Task<HospitalDto> UpdateAsync(HospitalDto hospitalDto);
            Task DeleteAsync(int id);
    }
}
