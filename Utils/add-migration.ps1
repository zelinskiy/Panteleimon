param(
    [Parameter(Mandatory = $true)]
    [string]$Name
)

dotnet ef migrations add $Name `
    --project Panteleimon.Application `
    --startup-project Panteleimon.Api `
    --output-dir Persistence\Migrations