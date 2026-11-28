using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FitnessClub.Builders;
using FitnessClub.Repositories;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Reports;

public class OperationsReport
{
    private readonly IMembershipRepository _membershipRepo;
    private readonly IVisitRepository _visitRepo;
    private readonly IClientRepository _clientRepo;
    private readonly ILogger<OperationsReport> _logger;

    public OperationsReport(IMembershipRepository membershipRepo, IVisitRepository visitRepo, IClientRepository clientRepo, ILogger<OperationsReport> logger)
    {
        _membershipRepo = membershipRepo;
        _visitRepo = visitRepo;
        _clientRepo = clientRepo;
        _logger = logger;
    }

    public bool CreateTable(string filePath, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("Начало формирования Excel-отчета за период с {Start} по {End}. Путь: {Path}",
            startDate.ToShortDateString(), endDate.ToShortDateString(), filePath);

        try
        {
            // LINQ: Получаем продажи и посещения за период
            var sales = _membershipRepo.ReadMemberships()
                .Where(m => m.PurchaseDate >= startDate && m.PurchaseDate <= endDate)
                .ToList();

            var visits = _visitRepo.ReadVisits()
                .Where(v => v.VisitDate >= startDate && v.VisitDate <= endDate)
                .ToList();

            // LINQ: Группируем по клиентам и суммируем
            var clientStats = _clientRepo.ReadClients()
                .Select(c => new
                {
                    ClientName = c.FullName,
                    SalesCount = sales.Count(s => s.ClientId == c.Id),
                    VisitsCount = visits.Count(v => v.ClientId == c.Id)
                })
                .Where(x => x.SalesCount > 0 || x.VisitsCount > 0)
                .ToList();

            _logger.LogInformation($"За период найдено: {sales.Count} продаж, {visits.Count} посещений, {clientStats.Count} активных клиентов.");

            var data = new List<string[]>
            {
                new[] { "Клиент", "Кол-во абонементов", "Кол-во посещений" }
            };

            foreach (var stat in clientStats)
            {
                data.Add(new[] { stat.ClientName, stat.SalesCount.ToString(), stat.VisitsCount.ToString() });
            }

            // Добавляем строку "Итого"
            data.Add(new[] { "ИТОГО", clientStats.Sum(x => x.SalesCount).ToString(), clientStats.Sum(x => x.VisitsCount).ToString() });

            new ExcelBuilder(filePath)
                .AddHeader($"Отчет за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}")
                .AddTable(data)
                .Build();

            _logger.LogInformation($"Excel-отчет успешно сформирован: {filePath}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании Excel-отчета за период {Start}-{End}", startDate, endDate);
            return false;
        }
    }
}