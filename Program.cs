using Admin_KHP.Models;
using Admin_KHP.Services;
using NPOI.SS.UserModel;

namespace Admin_KHP
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create sample employee data
            var employee = CreateSampleEmployee();

            // Create Excel service
            var excelService = new ExcelService();

            // Create workbook
            var workbook = excelService.CreateWorkbook();

            // Create a new sheet
            var sheet = workbook.CreateSheet(employee.FullName);

            // Write employee data to Excel
            excelService.WriteEmployeeDataToExcel(workbook, employee);

            // Save the workbook
            string filePath = "EmployeeData.xlsx";
            excelService.SaveWorkbook(workbook, filePath);

            Console.WriteLine($"Excel file created successfully: {filePath}");
        }

        static Employee CreateSampleEmployee()
        {
            return new Employee
            {
                FullName = "John Doe",
                HrID = "HR001",
                WorkdayID = "WD001",
                Position = "Software Engineer",
                BaseLocation = "New York",
                OfficeName = "Main Office",
                NoCluster = "Cluster A",
                JoiningDate = new DateTime(2020, 1, 15),
                GratuityEntitleDate = new DateTime(2020, 1, 15),
                Religion = "Christian",
                DateOfRegignation = "2024-01-15",
                LastWorkingDate = new DateTime(2024, 1, 15),
                Gender = "Male",
                ReasonForSepration = "Personal",
                ServiceYear = "4 years",
                NoticePayDeduct = 30,
                AnnualLeaveBalance = 15,
                GrossSalary = 75000,
                BasicSalary = 60000,
                SalaryDetails = new List<SalaryDetail>
                {
                    new SalaryDetail { GfEndYear = "2021", Balance = 5000 },
                    new SalaryDetail { GfEndYear = "2022", Balance = 5500 },
                    new SalaryDetail { GfEndYear = "2023", Balance = 6000 },
                    new SalaryDetail { GfEndYear = "2024", Balance = 6500 }
                },
                GratuityCalculation = new List<GratuityCalculation>
                {
                    new GratuityCalculation
                    {
                        LetterIndex = "A",
                        StartDate = new DateTime(2020, 1, 15),
                        EndDate = new DateTime(2021, 1, 14),
                        Balance = 5000,
                        YearGfDuration = 1,
                        Amount = 5000
                    },
                    new GratuityCalculation
                    {
                        LetterIndex = "B",
                        StartDate = new DateTime(2021, 1, 15),
                        EndDate = new DateTime(2022, 1, 14),
                        Balance = 5500,
                        YearGfDuration = 1,
                        Amount = 5500
                    },
                    new GratuityCalculation
                    {
                        LetterIndex = "C",
                        StartDate = new DateTime(2022, 1, 15),
                        EndDate = new DateTime(2023, 1, 14),
                        Balance = 6000,
                        YearGfDuration = 1,
                        Amount = 6000
                    },
                    new GratuityCalculation
                    {
                        LetterIndex = "D",
                        StartDate = new DateTime(2023, 1, 15),
                        EndDate = new DateTime(2024, 1, 14),
                        Balance = 6500,
                        YearGfDuration = 1,
                        Amount = 6500
                    }
                }
            };
        }
    }
}