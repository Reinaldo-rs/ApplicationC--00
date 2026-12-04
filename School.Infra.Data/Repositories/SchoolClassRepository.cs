using System;
using School.Domain.Entities;
using School.Domain.Interfaces;

namespace School.Infra.Data.Repositories;

public class SchoolClassRepository : ISchoolClassRepository
{
    public Task<SchoolClass> AddAsync(SchoolClass schoolClass)
    {
        throw new NotImplementedException();
    }

    public Task<SchoolClass> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<SchoolClass>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<SchoolClass> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<SchoolClass> UpdateAsync(SchoolClass schoolClass)
    {
        throw new NotImplementedException();
    }
}
