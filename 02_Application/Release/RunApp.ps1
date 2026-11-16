$ErrorActionPreference = "Stop"
$srcRoot = Join-Path $PSScriptRoot "..\..\01_SourceCode\VehicleRentalSystem"
if (-not (Test-Path $srcRoot)) {
    $srcRoot = Join-Path $PSScriptRoot "Source"
}
$csFiles = Get-ChildItem -Path $srcRoot -Recurse -Filter "*.cs" | Where-Object { $_.FullName -notmatch "\\obj\\|\\bin\\|Program\.cs" } | Select-Object -ExpandProperty FullName
Add-Type -Path $csFiles -ReferencedAssemblies "System.Windows.Forms", "System.Drawing", "System.Core", "System.Data"
[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)
$form = New-Object VehicleRentalSystem.Forms.MainForm
[System.Windows.Forms.Application]::Run($form)
