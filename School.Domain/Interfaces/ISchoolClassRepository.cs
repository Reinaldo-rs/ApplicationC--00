using System;
using School.Domain.Entities;

namespace School.Domain.Interfaces;

public interface ISchoolClassRepository
{
    Task<SchoolClass> GetByIdAsync(int id);
    Task<List<SchoolClass>> GetAllAsync();  //Fazer a paginação
    Task<SchoolClass> AddAsync(SchoolClass schoolClass);
    Task<SchoolClass> UpdateAsync(SchoolClass schoolClass);
    Task<SchoolClass> DeleteAsync(int id);
}
