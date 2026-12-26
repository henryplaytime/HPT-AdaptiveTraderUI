# 构建脚本 / Build script（SPT 5.0 / IL2CPP，net10.0）
#
# 用法 / Usage（Windows PowerShell 5.1 或 PowerShell 7 均可）：
#   powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build.ps1
#   （可选：-Configuration Debug）
#
# 前置条件 / Requirements:
#   - .NET 10 SDK
#   - 可访问 https://nuget.sp-tushonka.com/v3/index.json（仓库根目录的 nuget.config 已配好源与映射）
#   - 不需要本机安装 SPT 5.0（编译引用来自 NuGet 包）
#
# 产物 / Output:
#   artifacts\HPT-AdaptiveTraderUI.dll
#   （构建中间产物仍在 bin\ 与 obj\，已加入 .gitignore）

param(
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$csproj = Join-Path $root 'HPT-AdaptiveTraderUI.csproj'
$artifacts = Join-Path $root 'artifacts'
$assemblyName = 'HPT-AdaptiveTraderUI'

if (-not (Test-Path -LiteralPath $csproj)) {
    throw "找不到 csproj: $csproj"
}

Write-Host '== HPT-AdaptiveTraderUI (SPT 5.0 / IL2CPP) build ==' -ForegroundColor Cyan
Write-Host "csproj  = $csproj"

Push-Location $root
try {
    dotnet build $csproj -c $Configuration
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build 失败（exit $LASTEXITCODE）"
    }
} finally {
    Pop-Location
}

$candidates = @(
    (Join-Path $root "bin\$Configuration\$assemblyName.dll")
)
$dll = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $dll) {
    $dll = Get-ChildItem -Path (Join-Path $root 'bin') -Recurse -Filter "$assemblyName.dll" -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty FullName
}
if (-not $dll) {
    throw "构建成功但找不到 $assemblyName.dll"
}

New-Item -ItemType Directory -Force -Path $artifacts | Out-Null
$outDll = Join-Path $artifacts "$assemblyName.dll"
Copy-Item -LiteralPath $dll -Destination $outDll -Force

Write-Host "OK: $outDll" -ForegroundColor Green
Get-FileHash -LiteralPath $outDll -Algorithm SHA256 | Format-List
