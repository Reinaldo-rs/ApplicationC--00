using System;
using School.Domain.Entities;

namespace School.Domain.Interfaces;

public interface IScoreRepository
{
    Task<Score> GetByIdAsync(int id);
    Task<List<Score>> GetAllAsync();  //Fazer a paginação
    Task<Score> AddAsync(Course course);
    Task<Score> UpdateAsync(Course course);
    Task<Score> DeleteAsync(int id);
}
