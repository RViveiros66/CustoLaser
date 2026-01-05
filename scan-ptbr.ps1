$root = Split-Path -Parent $MyInvocation.MyCommand.Path

$terms = @(
  "Insumo","Insumos","Maquina","Maquinas","Orcamento","Orcamentos","Parametro","Parametros",
  "Categoria","Configuracao","Custo","Unidade","Medida","Chaves","Historico","Historicos"
)

$include = @("*.cs","*.cshtml","*.js","*.json","*.ps1","*.sln","*.csproj")

$hits = Get-ChildItem $root -Recurse -File -Include $include |
  Where-Object { $_.FullName -notmatch "\\bin\\|\\obj\\|\\.vs\\|\\Migrations\\.*Designer\\.cs$" } |
  ForEach-Object {
    $file = $_.FullName
    Select-String -Path $file -Pattern $terms -AllMatches -CaseSensitive:$false -ErrorAction SilentlyContinue |
      ForEach-Object {
        [PSCustomObject]@{
          File = $file
          Line = $_.LineNumber
          Match = ($_.Matches | ForEach-Object { $_.Value } | Select-Object -Unique) -join ", "
          Text = $_.Line.Trim()
        }
      }
  }

$nameHits = Get-ChildItem $root -Recurse -Force |
  Where-Object { $_.FullName -notmatch "\\bin\\|\\obj\\|\\.vs\\" } |
  Where-Object {
    $n = $_.Name
    foreach ($t in $terms) { if ($n -match $t) { return $true } }
    return $false
  } |
  ForEach-Object {
    [PSCustomObject]@{
      File = $_.FullName
      Line = ""
      Match = "NAME"
      Text = $_.Name
    }
  }

$all = @()
if ($hits) { $all += $hits }
if ($nameHits) { $all += $nameHits }

$out = Join-Path $root "ptbr-scan-report.csv"
$all | Sort-Object File, Line | Export-Csv $out -NoTypeInformation -Encoding UTF8
Write-Host "Report generated: $out"
