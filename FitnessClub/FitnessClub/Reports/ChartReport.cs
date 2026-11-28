using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitnessClub.Builders;
using FitnessClub.Repositories;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Reports
{
    public class ChartReport
    {
        private readonly IVisitRepository _visitRepo;
        private readonly IFitnessClassRepository _classRepo;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(IVisitRepository visitRepo, IFitnessClassRepository classRepo, ILogger<ChartReport> logger)
        {
            _visitRepo = visitRepo;
            _classRepo = classRepo;
            _logger = logger;
        }

        public bool CreateChart(string filePath, DateTime date)
        {
            _logger.LogInformation("Начало формирования PDF-отчета с диаграммой за {Date}. Путь: {Path}",
                date.ToShortDateString(), filePath);

            try
            {
                var visits = _visitRepo.ReadVisits()
                    .Where(v => v.VisitDate.Date == date.Date)
                    .ToList();

                var classes = _classRepo.ReadClasses().ToList();

                // LINQ: группируем по занятиям
                var chartData = visits
                    .GroupBy(v => v.ClassId)
                    .Select(g => new
                    {
                        ClassName = classes.FirstOrDefault(c => c.Id == g.Key)?.Name ?? "Неизвестно",
                        Count = g.Count()
                    })
                    .Select(x => (Caption: x.ClassName, Value: (double)x.Count))
                    .ToList();

                _logger.LogInformation($"Для диаграммы найдено {chartData.Count} уникальных занятий и {visits.Count} посещений за {date.ToShortDateString()}.");

                new PdfBuilder(filePath)
                    .AddHeader($"Посещения за {date:dd.MM.yyyy}")
                    .AddPieChart("Распределение по занятиям", chartData)
                    .Build();

                _logger.LogInformation($"PDF-отчет успешно сформирован: {filePath}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании PDF-отчета за {Date}", date);
                return false;
            }
        }
    }
}