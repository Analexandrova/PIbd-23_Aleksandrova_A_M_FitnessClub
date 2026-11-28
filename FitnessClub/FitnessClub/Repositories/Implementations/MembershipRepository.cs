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

internal class MembershipRepository : IMembershipRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<MembershipRepository> _logger;

    public MembershipRepository(AppDbContext context, ILogger<MembershipRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Membership> ReadMemberships()
    {
        _logger.LogInformation("Получение всех продаж абонементов");
        return _context.Memberships.AsNoTracking().ToList();
    }

    public Membership ReadMembershipById(int id)
    {
        _logger.LogInformation($"Получение абонемента по Id: {id}");
        return _context.Memberships.AsNoTracking().FirstOrDefault(m => m.Id == id)!;
    }

    public void CreateMembership(Membership membership)
    {
        _logger.LogInformation($"Создание абонемента для клиента ID: {membership.ClientId}");
        _context.Memberships.Add(membership);
        _context.SaveChanges();
    }

    public void UpdateMembership(Membership membership)
    {
        _logger.LogInformation($"Обновление абонемента: {membership.Id}");
        var existing = _context.Memberships.Find(membership.Id);
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(membership);
            _context.SaveChanges();
        }
    }

    public void DeleteMembership(int id)
    {
        _logger.LogInformation($"Удаление абонемента: {id}");
        var membership = _context.Memberships.Find(id);
        if (membership != null)
        {
            _context.Memberships.Remove(membership);
            _context.SaveChanges();
        }
    }
}