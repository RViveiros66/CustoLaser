<#
    criar-estrutura-safe.ps1
    Script seguro para criar a solução CustoLaser em C:\Laser\CustoLaser
    - Valida SDK
    - Protege arquivos existentes (pede confirmação antes de apagar)
    - Cria projetos, referências, pacotes e pastas
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$rootPath = "C:\Laser\CustoLaser"
$solutionName = "CustoLaser"
$projects = @{
    "Web" = "$solutionName.Web"
    "Domain" = "$solutionName.Domain"
    "Infra" = "$solutionName.Infra"
    "Application" = "$solutionName.Application"
    "Tests" = "$solutionName.Tests"
}

function Write-Ok { Write-Host "[OK]  " -ForegroundColor Green -NoNewline; Write-Host $args }
function Write-Warn { Write-Host "[WARN]" -ForegroundColor Yellow -NoNewline; Write-Host $args }
function Write-Err { Write-Host "[ERR] " -ForegroundColor Red -NoNewline; Write-Host $args }

# 1) Certifica-se que estamos na pasta correta
if (-not (Test-Path $rootPath)) {
    Write-Host "Criando pasta raiz: $rootPath"
    New-Item -ItemType Directory -Path $rootPath | Out-Null
}

Push-Location $rootPath

# 2) Verifica se existe global.json e cria se não existir (trava para 8.0.416)
$globalFile = Join-Path $rootPath "global.json"
if (-not (Test-Path $globalFile)) {
    $globalContent = '{ "sdk": { "version": "8.0.416", "rollForward": "disable" } }'
    Write-Warn "global.json não encontrado. Será criado com SDK 8.0.416."
    $globalContent | Out-File -FilePath $globalFile -Encoding utf8
} else {
    Write-Ok "global.json encontrado em $globalFile"
}

# 3) Verifica SDK atual
$dotnetVersion = & dotnet --version
Write-Host "dotnet --version = $dotnetVersion"
if ($dotnetVersion -notlike "8.*") {
    Write-Warn "SDK ativo não é .NET 8 (esperado 8.x). O script continuará, mas recomenda-se usar dotnet 8."
    # não aborta automaticamente, permite o usuário confirmar
    $resp = Read-Host "Deseja prosseguir mesmo assim? (s/n)"
    if ($resp -ne 's' -and $resp -ne 'S') {
        Write-Err "Execução cancelada pelo usuário. Corrija o SDK e execute novamente."
        Pop-Location
        exit 1
    }
} else {
    Write-Ok "SDK .NET 8 detectado."
}

# 4) Lista de items que o script criará
$expectedItems = @(
    "$rootPath\$solutionName.sln",
    "$rootPath\$($projects.Web)",
    "$rootPath\$($projects.Domain)",
    "$rootPath\$($projects.Infra)",
    "$rootPath\$($projects.Application)",
    "$rootPath\$($projects.Tests)"
)

# 5) Detecta conflitos existentes
$conflicts = @()
foreach ($item in $expectedItems) {
    if (Test-Path $item) { $conflicts += $item }
}

if ($conflicts.Count -gt 0) {
    Write-Warn "Foram detectados itens existentes que podem conflitar com a criação:"
    $conflicts | ForEach-Object { Write-Host "  - $_" }
    $confirm = Read-Host "Deseja apagar esses itens e continuar? (Digite 'APAGAR' para confirmar, outro para cancelar)"
    if ($confirm -ne "APAGAR") {
        Write-Err "Operação cancelada pelo usuário. Mova/backup os itens e execute novamente."
        Pop-Location
        exit 1
    }
    # Apaga com segurança
    foreach ($path in $conflicts) {
        try {
            Write-Warn "Apagando: $path"
            Remove-Item -LiteralPath $path -Recurse -Force -ErrorAction Stop
            Write-Ok "Apagado: $path"
        } catch {
            Write-Err "Falha ao apagar $path : $_"
            Pop-Location
            exit 1
        }
    }
}

# 6) Criar solução e projetos
Write-Host "Criando solução e projetos..."
try {
    dotnet new sln -n $solutionName | Out-Null

    dotnet new webapi -n $projects.Web -f net8.0 | Out-Null
    dotnet new classlib -n $projects.Domain -f net8.0 | Out-Null
    dotnet new classlib -n $projects.Infra -f net8.0 | Out-Null
    dotnet new classlib -n $projects.Application -f net8.0 | Out-Null
    dotnet new xunit -n $projects.Tests -f net8.0 | Out-Null

    # 7) Adicionar projetos à solução
    dotnet sln add ".\$($projects.Web)\$($projects.Web).csproj" | Out-Null
    dotnet sln add ".\$($projects.Domain)\$($projects.Domain).csproj" | Out-Null
    dotnet sln add ".\$($projects.Infra)\$($projects.Infra).csproj" | Out-Null
    dotnet sln add ".\$($projects.Application)\$($projects.Application).csproj" | Out-Null
    dotnet sln add ".\$($projects.Tests)\$($projects.Tests).csproj" | Out-Null

    # 8) Referências entre projetos
    dotnet add ".\$($projects.Web)\$($projects.Web).csproj" reference ".\$($projects.Application)\$($projects.Application).csproj" | Out-Null
    dotnet add ".\$($projects.Application)\$($projects.Application).csproj" reference ".\$($projects.Domain)\$($projects.Domain).csproj" | Out-Null
    dotnet add ".\$($projects.Infra)\$($projects.Infra).csproj" reference ".\$($projects.Domain)\$($projects.Domain).csproj" | Out-Null
    dotnet add ".\$($projects.Web)\$($projects.Web).csproj" reference ".\$($projects.Infra)\$($projects.Infra).csproj" | Out-Null
    dotnet add ".\$($projects.Tests)\$($projects.Tests).csproj" reference ".\$($projects.Domain)\$($projects.Domain).csproj" | Out-Null
    dotnet add ".\$($projects.Tests)\$($projects.Tests).csproj" reference ".\$($projects.Application)\$($projects.Application).csproj" | Out-Null

    Write-Ok "Projetos criados e adicionados à solução."
} catch {
    Write-Err "Erro ao criar projetos: $_"
    Pop-Location
    exit 1
}

# 9) Pacotes NuGet essenciais (Infra e Tests)
Write-Host "Adicionando pacotes NuGet..."
try {
    dotnet add ".\$($projects.Infra)\$($projects.Infra).csproj" package Microsoft.EntityFrameworkCore.SqlServer -v 8.* | Out-Null
    dotnet add ".\$($projects.Infra)\$($projects.Infra).csproj" package Microsoft.EntityFrameworkCore.Design -v 8.* | Out-Null
    dotnet add ".\$($projects.Infra)\$($projects.Infra).csproj" package Microsoft.EntityFrameworkCore.Tools -v 8.* | Out-Null

    dotnet add ".\$($projects.Tests)\$($projects.Tests).csproj" package Microsoft.EntityFrameworkCore.InMemory -v 8.* | Out-Null
    dotnet add ".\$($projects.Tests)\$($projects.Tests).csproj" package FluentAssertions | Out-Null
    dotnet add ".\$($projects.Tests)\$($projects.Tests).csproj" package coverlet.collector | Out-Null

    dotnet add ".\$($projects.Application)\$($projects.Application).csproj" package AutoMapper.Extensions.Microsoft.DependencyInjection | Out-Null

    Write-Ok "Pacotes NuGet adicionados."
} catch {
    Write-Warn "Falha ao adicionar algum pacote NuGet: $_"
}

# 10) Criar pastas internas
Write-Host "Criando pasta interna dos projetos..."
$dirs = @(
    "$($projects.Domain)\Models",
    "$($projects.Domain)\Models\Parametros",
    "$($projects.Domain)\Models\Orcamentos",
    "$($projects.Domain)\Models\Historicos",
    "$($projects.Domain)\Enums",
    "$($projects.Domain)\Services",
    "$($projects.Infra)\Context",
    "$($projects.Infra)\Mappings",
    "$($projects.Infra)\Repositories",
    "$($projects.Application)\DTOs",
    "$($projects.Application)\Services",
    "$($projects.Application)\Profiles",
    "$($projects.Web)\Controllers",
    "$($projects.Web)\DTOs",
    "$($projects.Tests)\Models",
    "$($projects.Tests)\Services"
)
foreach ($d in $dirs) {
    New-Item -ItemType Directory -Path $d -Force | Out-Null
}
Write-Ok "Pastas internas criadas."

# 11) Arquivos iniciais (placeholders)
$produtoPath = "$($projects.Domain)\Models\Produto.cs"
if (-not (Test-Path $produtoPath)) {
    @"
using System;
namespace $($projects.Domain).Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}
"@ | Out-File -FilePath $produtoPath -Encoding utf8
    Write-Ok "Placeholder Produto.cs criado."
}

$appDbContextPath = "$($projects.Infra)\Context\AppDbContext.cs"
if (-not (Test-Path $appDbContextPath)) {
    @"
using Microsoft.EntityFrameworkCore;
using $($projects.Domain).Models;

namespace $($projects.Infra).Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Produto> Produtos => Set<Produto>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // modelBuilder.ApplyConfiguration(new ProdutoMap());
        }
    }
}
"@ | Out-File -FilePath $appDbContextPath -Encoding utf8
    Write-Ok "Placeholder AppDbContext.cs criado."
}

# 12) Restaurar pacotes
Write-Host "Restaurando pacotes nuget (dotnet restore)..."
dotnet restore | Out-Null
Write-Ok "dotnet restore concluído."

Write-Host "`nEstrutura criada com sucesso em: $rootPath"
Write-Host "Abra $rootPath\$solutionName.sln no Visual Studio."
Pop-Location
