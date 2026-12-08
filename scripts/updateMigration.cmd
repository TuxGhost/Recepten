echo off
if "%1" == "" (
    echo no migration name
    exit /b 1
)
dotnet ef migrations add %1 ^
     --project ../Recepten.Data.SqLite/Recepten.Data.SqLite.csproj ^
     --startup-project ../Recepten.Aspire/Recepten.Aspire.ApiService/Recepten.Aspire.ApiService.csproj ^
     --output-dir ./Migrations/Recepten ^
     --framework net10.0 ^
     --context ReceptDbContext ^
     --verbose