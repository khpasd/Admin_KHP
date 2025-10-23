# Admin_KHP - Employee Data Excel Generator

This C# application generates Excel files with employee data using the NPOI library. It formats employee information, salary details, and gratuity calculations in a structured Excel format.

## Features

- **Employee Information**: Name, HR ID, Workday ID, Position, Location, etc.
- **Salary Details**: Multiple salary records with year and balance information
- **Gratuity Calculations**: Detailed gratuity calculations with date ranges and amounts
- **Excel Formatting**: Professional formatting with proper cell styling

## Project Structure

```
/workspace/
├── Models/
│   └── Employee.cs              # Data models for Employee, SalaryDetail, GratuityCalculation
├── Services/
│   ├── ExcelService.cs         # Main service for Excel operations
│   └── StyleHelper.cs          # Helper class for Excel cell formatting
├── Program.cs                   # Main application entry point
└── Admin_KHP.csproj            # Project file with dependencies
```

## Dependencies

- .NET 6.0
- NPOI 2.6.0 (for Excel file manipulation)

## Usage

1. **Build the project**:
   ```bash
   dotnet restore
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```

3. **Output**: The application will generate an `EmployeeData.xlsx` file with sample employee data.

## Customization

To use with your own data:

1. Modify the `CreateSampleEmployee()` method in `Program.cs` to use your actual employee data
2. Update the `Employee` model properties as needed
3. Adjust the Excel formatting in `ExcelService.cs` if required

## Excel Format

The application creates Excel files with the following structure:

- **Row 5-10**: Employee basic information (Name, Position, Location, etc.)
- **Row 11+**: Salary details (one row per salary record)
- **Empty row**: Separator
- **Following rows**: Gratuity calculations (one row per calculation)

## Sample Data

The application includes sample data for:
- Employee: John Doe
- 4 years of salary history
- 4 gratuity calculation periods
- Complete employee profile information