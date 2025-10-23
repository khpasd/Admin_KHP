using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Admin_KHP.Models;

namespace Admin_KHP.Services
{
    public class ExcelService
    {
        private readonly StyleHelper _styleHelper;

        public ExcelService()
        {
            _styleHelper = new StyleHelper();
        }

        public void WriteEmployeeDataToExcel(IWorkbook workbook, Employee emp)
        {
            var sheet = workbook.GetSheet(emp.FullName) ?? workbook.GetSheetAt(0);

            int rowIndex = 5; // starting row in template

            // --- Employee Info ---
            var row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            _styleHelper.SetCell(row, 1, "");
            _styleHelper.SetCell(row, 2, emp.FullName);
            _styleHelper.SetCell(row, 5, "");
            _styleHelper.SetCell(row, 7, emp.HrID);
            _styleHelper.SetCell(row, 8, "");
            _styleHelper.SetCell(row, 9, emp.WorkdayID);

            rowIndex++;
            row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            _styleHelper.SetCell(row, 1, "");
            _styleHelper.SetCell(row, 2, emp.Position);
            _styleHelper.SetCell(row, 5, "");
            _styleHelper.SetCell(row, 7, emp.BaseLocation);

            rowIndex++;
            row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            _styleHelper.SetCell(row, 1, "");
            _styleHelper.SetCell(row, 3, emp.OfficeName);
            _styleHelper.SetCell(row, 5, "");
            _styleHelper.SetCell(row, 8, emp.NoCluster);

            rowIndex++;
            row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            _styleHelper.SetCell(row, 1, "");
            _styleHelper.SetCell(row, 3, emp.JoiningDate.ToString("dd-MMM-yy"));
            _styleHelper.SetCell(row, 5, "");
            _styleHelper.SetCell(row, 8, emp.GratuityEntitleDate.ToString("dd-MMM-yy"));
            _styleHelper.SetCell(row, 10, "");
            _styleHelper.SetCell(row, 11, emp.Religion);

            rowIndex++;
            row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            _styleHelper.SetCell(row, 1, "");
            _styleHelper.SetCell(row, 3, emp.DateOfRegignation);
            _styleHelper.SetCell(row, 5, "");
            _styleHelper.SetCell(row, 8, emp.LastWorkingDate?.ToString("dd-MMM-yy") ?? "");
            _styleHelper.SetCell(row, 10, "");
            _styleHelper.SetCell(row, 11, emp.Gender);

            rowIndex++;
            row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            _styleHelper.SetCell(row, 1, "");
            _styleHelper.SetCell(row, 3, emp.ReasonForSepration);
            _styleHelper.SetCell(row, 5, "");
            _styleHelper.SetCell(row, 7, emp.ServiceYear);

            rowIndex++;

            // --- Salary Details ---
            int salaryStartRow = rowIndex;
            foreach (var sal in emp.SalaryDetails)
            {
                row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
                _styleHelper.SetCell(row, 0, sal.GfEndYear ?? "");
                _styleHelper.SetCell(row, 1, sal.Balance.ToString());

                // Only add fixed columns in the first row
                if (rowIndex == salaryStartRow)
                {
                    _styleHelper.SetCell(row, 2, $"{emp.NoticePayDeduct} Days");
                    _styleHelper.SetCell(row, 3, $"{emp.AnnualLeaveBalance} Days");
                    _styleHelper.SetCell(row, 4, emp.ServiceYear);
                    _styleHelper.SetCell(row, 5, emp.GrossSalary.ToString());
                    _styleHelper.SetCell(row, 6, emp.BasicSalary.ToString());
                }

                rowIndex++;
            }

            // Empty row
            rowIndex++;

            // --- Gratuity Calculation ---
            foreach (var g in emp.GratuityCalculation)
            {
                row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
                _styleHelper.SetCell(row, 0, g.LetterIndex);
                _styleHelper.SetCell(row, 1, g.StartDate?.ToString("dd-MMM-yy") ?? "");
                _styleHelper.SetCell(row, 2, g.EndDate?.ToString("dd-MMM-yy") ?? "");
                _styleHelper.SetCell(row, 3, $"({g.Balance} X {g.YearGfDuration} year/s)");
                _styleHelper.SetCell(row, 4, g.Amount.ToString());
                _styleHelper.SetCell(row, 5, g.YearGfDuration.ToString());

                rowIndex++;
            }

            // Empty row
            rowIndex++;
        }

        public IWorkbook CreateWorkbook()
        {
            return new XSSFWorkbook();
        }

        public void SaveWorkbook(IWorkbook workbook, string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            workbook.Write(fileStream, false);
        }
    }
}