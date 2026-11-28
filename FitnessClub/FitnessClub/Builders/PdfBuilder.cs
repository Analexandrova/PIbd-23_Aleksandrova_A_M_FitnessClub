using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using System.Collections.Generic;
using System.IO;

namespace FitnessClub.Builders
{
    public class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        // Статический конструктор, чтобы настроить шрифты один раз при запуске
        static PdfBuilder()
        {
            // Говорим библиотеке использовать наш резолвер шрифтов
            GlobalFontSettings.FontResolver = new CustomFontResolver();
        }

        public PdfBuilder(string filePath)
        {
            _filePath = filePath;
            _document = new Document();

            // Устанавливаем Arial по умолчанию
            _document.Styles["Normal"].Font.Name = "Arial";
        }

        public PdfBuilder AddHeader(string header)
        {
            var section = _document.AddSection();
            var paragraph = section.AddParagraph(header);
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 16;
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            if (data == null || data.Count == 0) return this;

            var section = _document.LastSection;
            var chart = section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);
            chart.Format.Font.Name = "Arial";

            var series = chart.SeriesCollection.AddSeries();
            foreach (var item in data)
            {
                series.Add(item.Value);
            }

            var xSeries = chart.XValues.AddXSeries();
            foreach (var item in data)
            {
                xSeries.Add(item.Caption);
            }

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

            var titleParagraph = chart.TopArea.AddParagraph(title);
            titleParagraph.Format.Font.Name = "Arial";
            titleParagraph.Format.Font.Bold = true;

            chart.TopArea.AddLegend();

            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }
    }

    // --- КЛАСС ДЛЯ ЗАГРУЗКИ ШРИФТОВ С ДИСКА ---
    public class CustomFontResolver : IFontResolver
    {
        public byte[] GetFont(string faceName)
        {
            // Ищем шрифт Arial в системной папке Windows
            string fontPath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Fonts), "arial.ttf");

            if (File.Exists(fontPath))
                return File.ReadAllBytes(fontPath);

            // Если Arial нет, пробуем Times New Roman
            fontPath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Fonts), "times.ttf");
            return File.Exists(fontPath) ? File.ReadAllBytes(fontPath) : null;
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            // Говорим библиотеке: "Какой бы шрифт ты ни просила, используй Arial"
            return new FontResolverInfo("Arial#");
        }
    }
}