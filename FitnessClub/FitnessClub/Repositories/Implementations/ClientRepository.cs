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

internal class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ClientRepository> _logger;

    public ClientRepository(AppDbContext context, ILogger<ClientRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Client> ReadClients()
    {
        _logger.LogInformation("Получение всех клиентов");
        return _context.Clients.AsNoTracking().ToList();
    }

    public Client ReadClientById(int id)
    {
        _logger.LogInformation($"Получение клиента по Id: {id}");
        return _context.Clients.AsNoTracking().FirstOrDefault(c => c.Id == id)!;
    }

    public void CreateClient(Client client)
    {
        _logger.LogInformation($"Создание клиента: {client.FullName}");
        _context.Clients.Add(client);
        _context.SaveChanges();
    }

    public void UpdateClient(Client client)
    {
        _logger.LogInformation($"Обновление клиента: {client.Id}");
        var existing = _context.Clients.Find(client.Id);
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(client);
            _context.SaveChanges();
        }
    }

    public void DeleteClient(int id)
    {
        _logger.LogInformation($"Удаление клиента: {id}");
        var client = _context.Clients.Find(id);
        if (client != null)
        {
            _context.Clients.Remove(client);
            _context.SaveChanges();
        }
    }
}