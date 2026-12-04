<#
.SYNOPSIS
  Builds app.html next to every YearYYYY/DayDD/viz.html, with that day's input.txt embedded.
.DESCRIPTION
  viz.html is the committed template (sample only). app.html carries the real input and is
  gitignored: puzzle inputs must not be redistributed.
.EXAMPLE
  ./build-viz.ps1            # all days
  ./build-viz.ps1 2026       # one year
  ./build-viz.ps1 2026 2     # one day
#>
param([int]$Year, [int]$Day)

$placeholder = '<textarea id="input" hidden></textarea>'
$dirs = Get-ChildItem -Path $PSScriptRoot -Filter viz.html -Recurse |
  Where-Object { $_.Directory.Parent.Name -match '^Year(\d{4})$' -and (-not $Year -or [int]$Matches[1] -eq $Year) } |
  Where-Object { $_.Directory.Name -match '^Day(\d{2})$' -and (-not $Day -or [int]$Matches[1] -eq $Day) } |
  ForEach-Object Directory

foreach ($dir in $dirs) {
  $template = Get-Content -Raw (Join-Path $dir viz.html)
  $inputFile = Join-Path $dir input.txt
  if (-not (Test-Path $inputFile)) { Write-Warning "$($dir.Parent.Name)/$($dir.Name): no input.txt, skipped"; continue }
  if (-not $template.Contains($placeholder)) { Write-Warning "$($dir.Parent.Name)/$($dir.Name): viz.html has no input placeholder, skipped"; continue }
  # A textarea decodes entities, so escaping & and < keeps any input intact.
  $data = (Get-Content -Raw $inputFile).Replace('&', '&amp;').Replace('<', '&lt;')
  $out = Join-Path $dir app.html
  Set-Content -Path $out -Value $template.Replace($placeholder, "<textarea id=`"input`" hidden>$data</textarea>") -NoNewline -Encoding utf8
  Write-Host "built $out"
}
