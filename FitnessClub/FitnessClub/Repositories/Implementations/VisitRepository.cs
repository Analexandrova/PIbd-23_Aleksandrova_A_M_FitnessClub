using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitnessClub.Entities;
using FitnessClub.Entities.Enum;
using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

internal class VisitRepository : IVisitRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<VisitRepository> _logger;

    public VisitRepository(AppDbContext context, ILogger<VisitRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Visit> ReadVisits()
    {
        _logger.LogInformation("Получение всех посещений");
        return _context.Visits.ToList();
    }

    public Visit ReadVisitById(int id)
    {
        _logger.LogInformation($"Получение посещения по Id: {id}");
        return _context.Visits.FirstOrDefault(v => v.Id == id)!;
    }

    // ⚠️ Транзакция для связи многие-ко-многим
    public void CreateVisit(Visit visit)
    {
        _logger.LogInformation($"Создание посещения: клиент {visit.ClientId} -> занятие {visit.ClassId}");

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.Visits.Add(visit);
            _context.SaveChanges();
            transaction.Commit();
            _logger.LogInformation("Посещение успешно создано");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании посещения");
            transaction.Rollback();
            throw;
        }
    }

    public void UpdateVisit(Visit visit)
    {
        _logger.LogInformation($"Обновление посещения: {visit.Id}");
        _context.Visits.Update(visit);
        _context.SaveChanges();
    }

    public void DeleteVisit(int id)
    {
        _logger.LogInformation($"Удаление посещения: {id}");
        var visit = _context.Visits.Find(id);
        if (visit != null)
        {
            _context.Visits.Remove(visit);
            _context.SaveChanges();
        }
    }
}