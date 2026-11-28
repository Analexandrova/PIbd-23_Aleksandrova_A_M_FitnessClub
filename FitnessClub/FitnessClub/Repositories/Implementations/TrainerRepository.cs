using FitnessClub.Data;
using FitnessClub.Entities;
using FitnessClub.Entities.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessClub.Repositories.Implementations;

internal class TrainerRepository : ITrainerRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<TrainerRepository> _logger;

    public TrainerRepository(AppDbContext context, ILogger<TrainerRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Trainer> ReadTrainers()
    {
        _logger.LogInformation("Получение всех тренеров");
        return _context.Trainers.AsNoTracking().ToList();
    }

    public Trainer ReadTrainerById(int id)
    {
        _logger.LogInformation($"Получение тренера по Id: {id}");
        return _context.Trainers.AsNoTracking().FirstOrDefault(t => t.Id == id)!;
    }

    public void CreateTrainer(Trainer trainer)
    {
        _logger.LogInformation($"Создание тренера: {trainer.FullName}");
        _context.Trainers.Add(trainer);
        _context.SaveChanges();
    }

    public void UpdateTrainer(Trainer trainer)
    {
        _logger.LogInformation($"Обновление тренера: {trainer.Id}");
        var existing = _context.Trainers.Find(trainer.Id);
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(trainer);
            _context.SaveChanges();
        }
    }

    public void DeleteTrainer(int id)
    {
        _logger.LogInformation($"Удаление тренера: {id}");
        var trainer = _context.Trainers.Find(id);
        if (trainer != null)
        {
            _context.Trainers.Remove(trainer);
            _context.SaveChanges();
        }
    }
}