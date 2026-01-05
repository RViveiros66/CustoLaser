$root = "C:\Laser\CustoLaser"

# Pastas que queremos analisar
$includeRoots = @(
  "$root\CustoLaser.Application",
  "$root\CustoLaser.Domain",
  "$root\CustoLaser.Infra",
  "$root\CustoLaser.Web"
)

# Extensões de interesse
$exts = @("*.cs","*.cshtml","*.js","*.json","*.sql")

# Termos PT mais comuns (você pode crescer essa lista depois)
$terms = @(
  "Insumo","Insumos",
  "Maquina","Maquinas",
  "Parametro","Parametros",
  "Produto","Produtos",
  "Categoria","Categorias",
  "Unidade","Unidades",
  "Custo",
  "Margem",
  "Lucro",
  "Preco","Preços","Preço",
  "Quantidade","Quantidades"
)

$out = Join-Path $root "ptbr-scan-clean.csv"

"File,Line,Match,Text" | Out-File $out -Encoding utf8

foreach ($base in $includeRoots) {
  foreach ($ext in $exts) {
    Get-ChildItem -Path $base -Recurse -File -Filter $ext -ErrorAction SilentlyContinue |
      Where-Object { $_.FullName -notmatch "\\bin\\|\\obj\\|\\Migrations\\|\\wwwroot\\lib\\|\\node_modules\\" } |
      ForEach-Object {
        $file = $_.FullName
        $lines = Get-Content $file -ErrorAction SilentlyContinue
        for ($i=0; $i -lt $lines.Count; $i++) {
          $lineText = $lines[$i]
          foreach ($t in $terms) {
            if ($lineText -match "\b$t\b") {
              $safe = $lineText.Replace('"','""')
              """$file"",""$($i+1)"",""$t"",""$safe""" | Out-File $out -Append -Encoding utf8
            }
          }
        }
      }
  }
}

Write-Host "Report generated: $out"
