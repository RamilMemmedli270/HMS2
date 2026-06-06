using HMS.DAL.Data;
using HMS.DAL.Entities;
using HMS.DAL.Repsoitories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.DAL.Repsoitories
{
    public class HospitalRepository : IHospitalRepository
    {
  private readonly HMSDbContext _context;

        public HospitalRepository(HMSDbContext context)
        {
            _context = context;
        }

        public async Task<Hospital> CreateAsync(Hospital hospital)
        {
            await _context.Hospitals.AddAsync(hospital);
            await _context.SaveChangesAsync();
            return hospital;
        }

        public async Task DeleteAsync(int id)
        {
            var hospital = await _context.Hospitals.FindAsync(id);
            if (hospital != null)
            {
                _context.Hospitals.Remove(hospital);
                await _context.SaveChangesAsync();
            }   
        }

        public async Task<IEnumerable<Hospital>> GetAllAsync()
        {
            var hospitals = await _context.Hospitals.ToListAsync();
            return hospitals;
        }

        public async Task<Hospital> GetByIdAsync(int id)
        {
            var hospital = await _context.Hospitals.FindAsync(id);
            return hospital;
        }

        public async Task<Hospital> UpdateAsync(Hospital hospital)
        {

            _context.Hospitals.Update(hospital);
            await _context.SaveChangesAsync();
            return hospital;
        }
    }
}
