using AutoMapper;
using HMS.BLL.Dtos;
using HMS.BLL.Services.Interfaces;
using HMS.DAL.Entities;
using HMS.DAL.Repsoitories.Interfaces;

namespace HMS.BLL.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _hospitalRepository;
        private readonly IMapper _mapper;
        public HospitalService(IHospitalRepository hospitalRepository, IMapper mapper)
        {
            _hospitalRepository = hospitalRepository;
            _mapper = mapper;
        }
        public async Task<HospitalDto> CreateAsync(HospitalDto hospitalDto)
        {
            var hospital = _mapper.Map<Hospital>(hospitalDto);
            await _hospitalRepository.CreateAsync(hospital);
            return _mapper.Map<HospitalDto>(hospital);
        }

        public async Task DeleteAsync(int id)
        {
            var hospital = await _hospitalRepository.GetByIdAsync(id);
            if (hospital != null)
            {
                await _hospitalRepository.DeleteAsync(id);
            }
        }

        public async Task<IEnumerable<HospitalDto>> GetAllAsync()
        {
            var hospitals = await _hospitalRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<HospitalDto>>(hospitals);
        }

        public async Task<HospitalDto> GetByIdAsync(int id)
        {
            var hospital = await _hospitalRepository.GetByIdAsync(id);
            return _mapper.Map<HospitalDto>(hospital);
        }

        public async Task<HospitalDto> UpdateAsync(HospitalDto hospitalDto)
        {
            var hospital = _mapper.Map<Hospital>(hospitalDto);
            await _hospitalRepository.UpdateAsync(hospital);
            return _mapper.Map<HospitalDto>(hospital);
        }
    }
}
