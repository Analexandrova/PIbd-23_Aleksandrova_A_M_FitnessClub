using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitnessClub.Builders;
using FitnessClub.Repositories;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Reports;

public class DirectoryReport
{
    private readonly IClientRepository _clientRepository;
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMembershipTypeRepository _typeRepository;
    private readonly ILogger<DirectoryReport> _logger;

    public DirectoryReport(IClientRepository clientRepository, ITrainerRepository trainerRepository, IMembershipTypeRepository typeRepository, ILogger<DirectoryReport> logger)
    {
        _clientRepository = clientRepository;
        _trainerRepository = trainerRepository;
        _typeRepository = typeRepository;
        _logger = logger;
    }

    public bool CreateDoc(string filePath, bool includeClients, bool includeTrainers, bool includeTypes)
    {
        _logger.LogInformation("Начало формирования Word-отчета. Выбрано: Клиенты={Clients}, Тренеры={Trainers}, Типы={Types}, Путь={Path}",
            includeClients, includeTrainers, includeTypes, filePath);

        try
        {
            var builder = new WordBuilder(filePath).AddHeader("Отчет по справочникам");

            if (includeClients)
            {
                var clientsData = _clientRepository.ReadClients()
                    .Select(c => new string[] { c.Id.ToString(), c.FullName, c.Phone })
                    .ToList();

                // Вставляем заголовки как первую строку
                clientsData.Insert(0, new string[] { "ID", "ФИО", "Телефон" });

                builder.AddSubHeader("Клиенты")
                       .AddTable(new[] { 1000, 3000, 2000 }, clientsData);
            }

            if (includeTrainers)
            {
                var trainersData = _trainerRepository.ReadTrainers()
                    .Select(t => new string[] { t.Id.ToString(), t.FullName, t.Specialization })
                    .ToList();

                trainersData.Insert(0, new string[] { "ID", "ФИО", "Специализация" });

                builder.AddSubHeader("Тренеры")
                       .AddTable(new[] { 1000, 3000, 2000 }, trainersData);
            }

            if (includeTypes)
            {
                var typesData = _typeRepository.ReadMembershipTypes()
                    .Select(t => new string[] { t.Id.ToString(), t.Name, t.Price.ToString(), t.DurationDays.ToString() })
                    .ToList();

                typesData.Insert(0, new string[] { "ID", "Название", "Цена", "Дней" });

                builder.AddSubHeader("Типы абонементов")
                       .AddTable(new[] { 1000, 2500, 1500, 1000 }, typesData);
            }

            builder.Build();
            _logger.LogInformation($"Word-отчет успешно сформирован: {filePath}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании Word-отчета: {Path}", filePath);
            return false;
        }
    }
}