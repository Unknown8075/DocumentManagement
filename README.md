# Document Management Test

## Requirements
- .NET 7 SDK
- SQL Server LocalDB

## How to run

1. Clone the repo
2. Open the solution in Visual Studio
3. Set DocumentManagement as startup project
4. Run the following in Package Manager Console:

Add-Migration Initial
Update-Database

5. Press F5

## URLs

Upload:
https://localhost:7019/Upload

Approvals:
https://localhost:7019/Approvals?role=Reviewer
https://localhost:7019/Approvals?role=Manager
https://localhost:7019/Approvals?role=Finance

Reports:
https://localhost:7019/Reports
