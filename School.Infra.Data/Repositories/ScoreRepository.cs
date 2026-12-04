using System;
using School.Domain.Entities;
using School.Domain.Interfaces;

namespace School.Infra.Data.Repositories;

public class ScoreRepository : IScoreRepository
{
    public Task<Score> AddAsync(Course course)
    {
        throw new NotImplementedException();
    }

    public Task<Score> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Score>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Score> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Score> UpdateAsync(Course course)
    {
        throw new NotImplementedException();
    }
}
