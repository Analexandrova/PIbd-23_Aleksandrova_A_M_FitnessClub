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

internal class MembershipTypeRepository : IMembershipTypeRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<MembershipTypeRepository> _logger;

    public MembershipTypeRepository(AppDbContext context, ILogger<MembershipTypeRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<MembershipType> ReadMembershipTypes()
    {
        _logger.LogInformation("Получение всех типов абонементов");
        return _context.MembershipTypes.AsNoTracking().ToList();
    }

    public MembershipType ReadMembershipTypeById(int id)
    {
        _logger.LogInformation($"Получение типа абонемента по Id: {id}");
        return _context.MembershipTypes.AsNoTracking().FirstOrDefault(m => m.Id == id)!;
    }

    public void CreateMembershipType(MembershipType type)
    {
        _logger.LogInformation($"Создание типа абонемента: {type.Name}");
        _context.MembershipTypes.Add(type);
        _context.SaveChanges();
    }

    public void UpdateMembershipType(MembershipType type)
    {
        _logger.LogInformation($"Обновление типа абонемента: {type.Id}");
        var existing = _context.MembershipTypes.Find(type.Id);
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(type);
            _context.SaveChanges();
        }
    }

    public void DeleteMembershipType(int id)
    {
        _logger.LogInformation($"Удаление типа абонемента: {id}");
        var type = _context.MembershipTypes.Find(id);
        if (type != null)
        {
            _context.MembershipTypes.Remove(type);
            _context.SaveChanges();
        }
    }
}