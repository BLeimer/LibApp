param (
	$migrationName,
	[switch]$add = $false,
	[switch]$remove = $false,
	[switch]$updateDB = $false
)

if ($add)
{
	if($migrationName -eq $null)
	{
		Write-Host "missing -migrationName parameter"
		exit
	}
	dotnet ef migrations add $migrationName -p Lib.Data -s Lib.Server -c AppDbContext -v
	dotnet ef migrations script -p Lib.Data -s Lib.Server -c AppDbContext -o Lib.Data/Migrations/MigrationSql/Migration.sql --idempotent
}
if($remove)
{
	dotnet ef migrations remove -p Lib.Data -s Lib.Server -c AppDbContext -v
	dotnet ef migrations script -p Lib.Data -s Lib.Server -c AppDbContext -o Lib.Data/Migrations/MigrationSql/Migration.sql --idempotent
}
if($updateDB)
{
	if ($migrationName -eq $null) {
		dotnet ef database update -p Lib.Data -s Lib.Server -c AppDbContext -v	
	} else {
		dotnet ef database update -p Lib.Data -s Lib.Server -c AppDbContext $migrationName -v
	}
}