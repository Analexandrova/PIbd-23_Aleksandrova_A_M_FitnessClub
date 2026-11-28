using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.IO;

namespace FitnessClub.Builders;

public class ExcelBuilder
{
    private readonly string _filePath;
    private readonly SheetData _sheetData = new SheetData();
    private uint _rowIndex = 1;

    public ExcelBuilder(string filePath)
    {
        if (File.Exists(filePath)) File.Delete(filePath);
        _filePath = filePath;
    }

    public ExcelBuilder AddHeader(string header)
    {
        var row = new Row { RowIndex = _rowIndex++ };
        var cell = new Cell { DataType = CellValues.String, CellValue = new CellValue(header) };
        row.Append(cell);
        _sheetData.Append(row);
        return this;
    }

    public ExcelBuilder AddTable(List<string[]> data)
    {
        foreach (var rowData in data)
        {
            var row = new Row { RowIndex = _rowIndex++ };
            foreach (var cellData in rowData)
            {
                var cell = new Cell { DataType = CellValues.String, CellValue = new CellValue(cellData) };
                row.Append(cell);
            }
            _sheetData.Append(row);
        }
        return this;
    }

    public void Build()
    {
        using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
        var workbookPart = spreadsheetDocument.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        worksheetPart.Worksheet = new Worksheet(_sheetData);

        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        var sheet = new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Отчет"
        };
        sheets.Append(sheet);
        workbookPart.Workbook.Save();
    }
}