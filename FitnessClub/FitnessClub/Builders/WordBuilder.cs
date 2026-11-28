using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.IO;
using System.Linq;

namespace FitnessClub.Builders
{
    public class WordBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            _filePath = filePath;
            _document = new Document();
            _body = _document.AppendChild(new Body());
        }

        // Красивый заголовок по центру
        public WordBuilder AddHeader(string header)
        {
            var paragraph = _body.AppendChild(new Paragraph());

            // Выравнивание по центру
            paragraph.AppendChild(new ParagraphProperties(
                new Justification { Val = JustificationValues.Center }
            ));

            var run = paragraph.AppendChild(new Run());
            // Жирный шрифт и размер
            run.AppendChild(new RunProperties(
                new Bold(),
                new FontSize { Val = "32" } // 16pt
            ));
            run.AppendChild(new Text(header));

            return this;
        }

        // Подзаголовок (например, "Клиенты"), выровнен по левому краю, жирный
        public WordBuilder AddSubHeader(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());

            // Отступы сверху и снизу
            paragraph.AppendChild(new ParagraphProperties(
                new SpacingBetweenLines { Before = "240", After = "120" }
            ));

            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new RunProperties(
                new Bold(),
                new FontSize { Val = "24" } // 12pt
            ));
            run.AppendChild(new Text(text));

            return this;
        }

        // Таблица с границами (без цветов)
        public WordBuilder AddTable(int[] widths, List<string[]> data)
        {
            if (data == null || data.Count == 0) return this;

            var table = new Table();

            // Настройка границ
            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            ));

            // Первая строка (Шапка таблицы) - жирная
            var headerRow = new TableRow();
            foreach (var header in data[0])
            {
                var cell = new TableCell(
                    new Paragraph(
                        new Run(
                            new RunProperties(new Bold()),
                            new Text(header)
                        )
                    )
                );
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            // Данные (остальные строки)
            foreach (var rowData in data.Skip(1))
            {
                var row = new TableRow();
                foreach (var cellData in rowData)
                {
                    var cell = new TableCell(
                        new Paragraph(
                            new Run(new Text(cellData))
                        )
                    );
                    row.Append(cell);
                }
                table.Append(row);
            }

            _body.Append(table);
            return this;
        }

        public void Build()
        {
            using var wordDoc = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDoc.AddMainDocumentPart();
            mainPart.Document = _document;
            mainPart.Document.Save();
        }
    }
}