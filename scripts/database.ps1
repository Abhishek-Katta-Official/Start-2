param(
    [Parameter(Mandatory = $true, Position = 0)]
    [ValidateSet('add', 'update', 'remove', 'list', 'script', 'drop')]
    [string] $Command,

    [Parameter(Position = 1)]
    [string] $MigrationName,

    [string[]] $Brick
)

$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$bricksFolder = Join-Path $repositoryRoot 'src/Bricks'

$systemsFolder = Join-Path $repositoryRoot 'src/Systems'

$infrastructureProjects = @(Get-ChildItem -Path $bricksFolder -Directory) + @(Get-ChildItem -Path $systemsFolder -Directory -ErrorAction SilentlyContinue) |
    Sort-Object Name |
    Where-Object { -not $Brick -or $Brick -contains ($_.Name -replace '^\d+\.', '') } |
    ForEach-Object {
        $brickName = $_.Name -replace '^\d+\.', ''
        [pscustomobject]@{
            Brick   = $brickName
            Project = Join-Path $_.FullName "Matrimony.$brickName.Infrastructure"
            Context = "$($brickName)DbContext"
        }
    }

if ($Command -eq 'add' -and -not $MigrationName) {
    throw 'Usage: ./scripts/database.ps1 add <MigrationName> [-Brick Profile,Member]'
}

if ($Command -eq 'drop') {
    $first = $infrastructureProjects | Select-Object -First 1
    dotnet ef database drop --force --project $first.Project --context $first.Context
    exit $LASTEXITCODE
}

dotnet build (Join-Path $repositoryRoot 'Matrimony.sln') --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

$scriptFolder = Join-Path $repositoryRoot 'artifacts/sql'

foreach ($item in $infrastructureProjects) {
    Write-Host "== $($item.Brick)" -ForegroundColor Cyan

    switch ($Command) {
        'add'    { dotnet ef migrations add $MigrationName --project $item.Project --context $item.Context --output-dir Persistence/Migrations --no-build }
        'update' { dotnet ef database update --project $item.Project --context $item.Context --no-build }
        'remove' { dotnet ef migrations remove --project $item.Project --context $item.Context }
        'list'   { dotnet ef migrations list --project $item.Project --context $item.Context --no-build }
        'script' {
            New-Item -ItemType Directory -Force $scriptFolder | Out-Null
            dotnet ef migrations script --idempotent --project $item.Project --context $item.Context --no-build --output (Join-Path $scriptFolder "$($item.Brick).sql")
        }
    }

    if ($LASTEXITCODE -ne 0) { throw "$Command failed for $($item.Brick)" }
}
