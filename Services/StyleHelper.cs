using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Admin_KHP.Services
{
    public class StyleHelper
    {
        public void SetCell(IRow row, int columnIndex, object value)
        {
            var cell = row.GetCell(columnIndex) ?? row.CreateCell(columnIndex);
            
            switch (value)
            {
                case string strValue:
                    cell.SetCellValue(strValue);
                    break;
                case decimal decimalValue:
                    cell.SetCellValue((double)decimalValue);
                    break;
                case int intValue:
                    cell.SetCellValue(intValue);
                    break;
                case double doubleValue:
                    cell.SetCellValue(doubleValue);
                    break;
                case DateTime dateValue:
                    cell.SetCellValue(dateValue);
                    break;
                case null:
                    cell.SetCellValue(string.Empty);
                    break;
                default:
                    cell.SetCellValue(value.ToString() ?? string.Empty);
                    break;
            }
        }

        public void ApplyHeaderStyle(IRow row, int startColumn, int endColumn)
        {
            var workbook = row.Sheet.Workbook;
            var headerStyle = workbook.CreateCellStyle();
            var headerFont = workbook.CreateFont();
            
            headerFont.IsBold = true;
            headerFont.FontHeightInPoints = 12;
            headerStyle.SetFont(headerFont);
            headerStyle.FillForegroundColor = IndexedColors.LightBlue.Index;
            headerStyle.FillPattern = FillPattern.SolidForeground;
            headerStyle.Alignment = HorizontalAlignment.Center;
            headerStyle.VerticalAlignment = VerticalAlignment.Center;
            headerStyle.BorderTop = BorderStyle.Thin;
            headerStyle.BorderBottom = BorderStyle.Thin;
            headerStyle.BorderLeft = BorderStyle.Thin;
            headerStyle.BorderRight = BorderStyle.Thin;

            for (int i = startColumn; i <= endColumn; i++)
            {
                var cell = row.GetCell(i) ?? row.CreateCell(i);
                cell.CellStyle = headerStyle;
            }
        }

        public void ApplyDataStyle(IRow row, int startColumn, int endColumn)
        {
            var workbook = row.Sheet.Workbook;
            var dataStyle = workbook.CreateCellStyle();
            var dataFont = workbook.CreateFont();
            
            dataFont.FontHeightInPoints = 10;
            dataStyle.SetFont(dataFont);
            dataStyle.Alignment = HorizontalAlignment.Left;
            dataStyle.VerticalAlignment = VerticalAlignment.Center;
            dataStyle.BorderTop = BorderStyle.Thin;
            dataStyle.BorderBottom = BorderStyle.Thin;
            dataStyle.BorderLeft = BorderStyle.Thin;
            dataStyle.BorderRight = BorderStyle.Thin;

            for (int i = startColumn; i <= endColumn; i++)
            {
                var cell = row.GetCell(i) ?? row.CreateCell(i);
                cell.CellStyle = dataStyle;
            }
        }
    }
}