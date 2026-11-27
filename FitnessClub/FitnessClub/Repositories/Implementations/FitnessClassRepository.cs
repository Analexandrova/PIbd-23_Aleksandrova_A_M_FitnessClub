using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitnessClub.Entities.Enum;
using FitnessClub.Entities;
using FitnessClub.Data;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

internal class FitnessClassRepository : IFitnessClassRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<FitnessClassRepository> _logger;

    public FitnessClassRepository(AppDbContext context, ILogger<FitnessClassRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<FitnessClass> ReadClasses()
    {
        _logger.LogInformation("Получение всех занятий");
        return _context.FitnessClasses.ToList();
    }

    public FitnessClass ReadClassById(int id)
    {
        _logger.LogInformation($"Получение занятия по Id: {id}");
        return _context.FitnessClasses.FirstOrDefault(c => c.Id == id)!;
    }

    public void CreateClass(FitnessClass fitnessClass)
    {
        _logger.LogInformation($"Создание занятия: {fitnessClass.Name}");
        _context.FitnessClasses.Add(fitnessClass);
        _context.SaveChanges();
    }

    public void UpdateClass(FitnessClass fitnessClass)
    {
        _logger.LogInformation($"Обновление занятия: {fitnessClass.Id}");
        _context.FitnessClasses.Update(fitnessClass);
        _context.SaveChanges();
    }

    public void DeleteClass(int id)
    {
        _logger.LogInformation($"Удаление занятия: {id}");
        var fitnessClass = _context.FitnessClasses.Find(id);
        if (fitnessClass != null)
        {
            _context.FitnessClasses.Remove(fitnessClass);
            _context.SaveChanges();
        }
    }
}