param (
    [string]$DatabaseHost = "localhost",
    [string]$TargetDatabase = "enterprise_hospital_db",
    [string]$Username = "hospital_admin",
    [string]$BackupFilePath
)

if (-not (Test-Path -Path $BackupFilePath)) {
    Write-Host "Backup file not found at: $BackupFilePath" -ForegroundColor Red
    exit 1
}

Write-Host "Starting PostgreSQL database restore into $TargetDatabase from $BackupFilePath..." -ForegroundColor Yellow
$env:PGPASSWORD = "SecurePassword123!"
& pg_restore -h $DatabaseHost -U $Username -d $TargetDatabase -v --clean --if-exists $BackupFilePath

if ($LASTEXITCODE -eq 0) {
    Write-Host "Database restore completed successfully into $TargetDatabase" -ForegroundColor Green
} else {
    Write-Host "Database restore failed!" -ForegroundColor Red
    exit 1
}
