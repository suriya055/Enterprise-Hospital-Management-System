param (
    [string]$DatabaseHost = "localhost",
    [string]$DatabaseName = "enterprise_hospital_db",
    [string]$Username = "hospital_admin",
    [string]$BackupDirectory = "C:\Backups\HospitalDB"
)

$Timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$BackupFile = Join-Path -Path $BackupDirectory -ChildPath "hospital_db_backup_$Timestamp.sql"

if (-not (Test-Path -Path $BackupDirectory)) {
    New-Item -ItemType Directory -Path $BackupDirectory -Force | Out-Null
}

Write-Host "Starting PostgreSQL database backup for $DatabaseName..." -ForegroundColor Green
$env:PGPASSWORD = "SecurePassword123!"
& pg_dump -h $DatabaseHost -U $Username -d $DatabaseName -F c -b -v -f $BackupFile

if ($LASTEXITCODE -eq 0) {
    Write-Host "Database backup completed successfully: $BackupFile" -ForegroundColor Green
} else {
    Write-Host "Database backup failed!" -ForegroundColor Red
    exit 1
}
