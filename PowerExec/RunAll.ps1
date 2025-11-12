param(
    [string]$ProtocolChoice = "2"
)

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class WinAPI {
    [DllImport("user32.dll")]
    public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    public static extern bool SetWindowText(IntPtr hWnd, string lpString);
    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
}
"@

$solutionPath = "D:\Projects-PAD\Agent Grpc"

if (!(Test-Path $solutionPath))
{
    Write-Host "Solution path is invalid!" -ForegroundColor Red
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit
}

$protocolConfig = @{
    "1" = @{
        Name = "HTTP"
        BrokerUrls = @("http://127.0.0.1:5000")
        PublisherUrl = "http://127.0.0.1:5000"
        SubscriberUrl = "http://127.0.0.1:0"
    }
    "2" = @{
        Name = "HTTPS"
        BrokerUrls = @("https://127.0.0.1:5001")
        PublisherUrl = "https://127.0.0.1:5001"
        SubscriberUrl = "https://127.0.0.1:0"
    }
    "3" = @{
        Name = "HTTP + HTTPS"
        BrokerUrls = @("http://127.0.0.1:5000", "https://127.0.0.1:5001")
        PublisherUrl = "https://127.0.0.1:5001"
        SubscriberUrl = "https://127.0.0.1:0"
    }
}

if (-not $protocolConfig.ContainsKey($ProtocolChoice)) {
    Write-Host "Invalid protocol choice! Using HTTPS as default." -ForegroundColor Red
    $ProtocolChoice = "2"
}

$config = $protocolConfig[$ProtocolChoice]
$protocol = $config.Name

Write-Host "=== Agent gRPC System Launcher ===" -ForegroundColor Cyan
Write-Host "Protocol: $protocol" -ForegroundColor Green
Write-Host "Broker URLs: $($config.BrokerUrls -join ', ')" -ForegroundColor Yellow
Write-Host "Publisher URL: $($config.PublisherUrl)" -ForegroundColor Yellow
Write-Host "Subscriber URL: $($config.SubscriberUrl)" -ForegroundColor Yellow
Write-Host ""

Set-Location -Path $solutionPath

Write-Host "Building solution..." -ForegroundColor Yellow
$buildResult = dotnet build

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed! Please check for errors." -ForegroundColor Red
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit
}

Write-Host "Build successful!" -ForegroundColor Green

$brokerExePath = "D:\Projects-PAD\Agent Grpc\Broker\bin\Debug\net9.0\Broker.exe"
$publisherExePath = "D:\Projects-PAD\Agent Grpc\Sender\bin\Debug\net9.0\Sender.exe"
$subscriberExePath = "D:\Projects-PAD\Agent Grpc\Receiver\bin\Debug\net9.0\Receiver.exe"

$missingFiles = @()
if (!(Test-Path $brokerExePath)) { $missingFiles += "Broker.exe" }
if (!(Test-Path $publisherExePath)) { $missingFiles += "Sender.exe" }
if (!(Test-Path $subscriberExePath)) { $missingFiles += "Receiver.exe" }

if ($missingFiles.Count -gt 0) {
    Write-Host "Missing executable files: $($missingFiles -join ', ')" -ForegroundColor Red
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit
}

$env:BROKER_URLS = $config.BrokerUrls -join ';'
$env:PUBLISHER_URL = $config.PublisherUrl
$env:SUBSCRIBER_URL = $config.SubscriberUrl

Write-Host "Environment variables set successfully!" -ForegroundColor Green

$processes = @()

function Start-ProcessWithWindow {
    param(
        [string]$ExePath,
        [string]$WindowTitle,
        [int]$X,
        [int]$Y,
        [int]$Width,
        [int]$Height
    )

    $process = Start-Process -FilePath $ExePath -PassThru
    Start-Sleep -Seconds 2

    $attempts = 0
    do {
        Start-Sleep -Milliseconds 500
        $hwnd = [WinAPI]::GetForegroundWindow()
        $attempts++
    } while ($hwnd -eq [IntPtr]::Zero -and $attempts -lt 10)

    if ($hwnd -ne [IntPtr]::Zero) {
        [WinAPI]::MoveWindow($hwnd, $X, $Y, $Width, $Height, $true)
        [WinAPI]::SetWindowText($hwnd, $WindowTitle)
    }

    return $process
}

Write-Host "Starting Broker..." -ForegroundColor Green
$processes += Start-ProcessWithWindow -ExePath $brokerExePath -WindowTitle "BROKER ($protocol)" -X 0 -Y 0 -Width 1200 -Height 600

Write-Host "Starting Publishers..." -ForegroundColor Green
for ($i = 1; $i -le 2; $i++) {
    $x = if ($i -eq 1) { 0 } else { 610 }
    $processes += Start-ProcessWithWindow -ExePath $publisherExePath -WindowTitle "PUBLISHER $i ($protocol)" -X $x -Y 610 -Width 600 -Height 400
}

Write-Host "Starting Receivers..." -ForegroundColor Green
$subWidth = 600
$subHeight = 250
$subX = 1220
for ($i = 0; $i -lt 3; $i++) {
    $processes += Start-ProcessWithWindow -ExePath $subscriberExePath -WindowTitle "RECEIVER $( $i + 1 ) ($protocol)" -X $subX -Y ($i * $subHeight) -Width $subWidth -Height $subHeight
}

Write-Host ""
Write-Host "=== System Started Successfully ===" -ForegroundColor Green
Write-Host "Protocol: $protocol" -ForegroundColor Yellow
Write-Host "Components Running:" -ForegroundColor Yellow
Write-Host "  - 1 Broker" -ForegroundColor White
Write-Host "  - 2 Publishers" -ForegroundColor White
Write-Host "  - 3 Receivers" -ForegroundColor White
Write-Host ""
Write-Host "Commands:" -ForegroundColor Cyan
Write-Host "  - 'close' : Terminate all applications" -ForegroundColor White
Write-Host "  - 'status': Show process status" -ForegroundColor White
Write-Host "  - 'exit'  : Close this PowerShell window (applications continue running)" -ForegroundColor White
Write-Host ""

while ($true) {
    $input = Read-Host "PowerExec"

    switch ($input.ToLower()) {
        "close" {
            Write-Host "Terminating all applications..." -ForegroundColor Yellow
            $terminatedCount = 0
            foreach ($process in $processes) {
                if ($process -and !$process.HasExited) {
                    $process.Kill()
                    $terminatedCount++
                }
            }
            Write-Host "Terminated $terminatedCount applications." -ForegroundColor Green

            Remove-Item Env:BROKER_URLS -ErrorAction SilentlyContinue
            Remove-Item Env:PUBLISHER_URL -ErrorAction SilentlyContinue
            Remove-Item Env:SUBSCRIBER_URL -ErrorAction SilentlyContinue

            Write-Host "Press any key to exit..."
            $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
            exit
        }
        "status" {
            Write-Host "`nProcess Status:" -ForegroundColor Cyan
            $running = 0
            foreach ($process in $processes) {
                if ($process -and !$process.HasExited) {
                    $status = "Running"
                    $running++
                } else {
                    $status = "Stopped"
                }
                Write-Host "  - $($process.ProcessName): $status" -ForegroundColor White
            }
            Write-Host "Running: $running/$($processes.Count)" -ForegroundColor Yellow
        }
        "exit" {
            Write-Host "Closing PowerExec. Applications will continue running." -ForegroundColor Yellow
            exit
        }
        default {
            Write-Host "Unknown command. Available: close, status, exit" -ForegroundColor Red
        }
    }
}