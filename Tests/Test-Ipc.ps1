#requires -Version 7.3
param([string]$Dotnet = 'dotnet', [switch]$Browser, [switch]$SteamKit)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$zip = Join-Path $root 'ASF-generic.zip'
if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne '54f82576cf49f24eefb4d3046d8c2c2268b3191bc0a1aee8b55d69432b5e53ff') {
    throw 'Unexpected ASF release'
}
$exe = (Get-Command $Dotnet -CommandType Application).Source
$dir = Join-Path $PSScriptRoot ("bin/ipc-" + [guid]::NewGuid().ToString('N'))
Expand-Archive $zip -DestinationPath $dir
$plugins = New-Item -ItemType Directory (Join-Path $dir 'plugins/ASFAchievementManager')
Copy-Item (Join-Path $root 'Plugin/bin/Release/net11.0/ASFAchievementManager.dll') $plugins.FullName
Copy-Item (Join-Path $root 'Plugin/bin/Release/net11.0/www') $plugins.FullName -Recurse
$config = Join-Path $dir 'config/ASF.json'
$headers = @{ Authentication = [guid]::NewGuid().ToString('N') }
$base = 'http://127.0.0.1:0'
@{ Kestrel = @{ Endpoints = @{ Http = @{ Url = $base } } } } | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $dir 'config/IPC.config')
foreach ($bot in 'SmokeA','SmokeB') {
    Set-Content (Join-Path $dir "config/$bot.json") '{"Enabled":false}'
}
$log = Join-Path $dir 'stdout.txt'
function Test-ManagerResponse($path, $expected, $auth, $body = $null) {
    $request = @{ Uri = "$base$path"; Headers = $auth; SkipHttpErrorCheck = $true; NoProxy = $true; TimeoutSec = 10 }
    if ($body) {
        $request.Method = 'Post'
        $request.Body = $body
        $request.ContentType = 'application/json'
    }
    $response = Invoke-WebRequest @request
    if ($response.StatusCode -ne $expected) { throw "$path expected $expected, got $($response.StatusCode)" }
    Write-Host "$expected $path"
    return ($response.Content | ConvertFrom-Json -AsHashtable)
}
$process = $null
try {
    @{ IPC = $true; IPCPassword = $headers.Authentication; Headless = $true; UpdatePeriod = 0; Statistics = $false
       ASFAchievementManager = @{ LogBotEvents = $true; SteamKitApps = @(if ($SteamKit) {620}) } } | ConvertTo-Json -Depth 5 | Set-Content $config
    $process = Start-Process $exe -WorkingDirectory $dir -ArgumentList 'ArchiSteamFarm.dll --no-restart --no-config-migrate' -WindowStyle Hidden -RedirectStandardOutput $log -RedirectStandardError (Join-Path $dir 'stderr.txt') -PassThru
    for ($i = 0; $i -lt 100; $i++) {
        Start-Sleep -Milliseconds 500
        $output = Get-Content $log -Raw
        if ($process.HasExited) { throw "ASF stopped, see $log" }
        if ($output -match 'registered SmokeA' -and $output -match 'registered SmokeB' -and $output -match 'http://127\.0\.0\.1:[1-9][0-9]+') {
            $base = $Matches[0]
            break
        }
    }
    if ($base.EndsWith(':0')) { throw "ASF did not start, see $log" }
    $api = '/Api/ASFAchievementManager'
    foreach ($asset in '','index.html','ui.css','themes.css','languages.js','app.js','summit.svg') {
        $web = Invoke-WebRequest "$base/ASFAchievementManager/$asset" -NoProxy
        if ($web.StatusCode -ne 200 -or $web.RawContentLength -lt 100) { throw "Missing asset $asset" }
        if (!$asset -and $web.Content -notmatch 'Exadious Achievement Manager') { throw 'Wrong landing page' }
        Write-Host "200 /ASFAchievementManager/$asset"
    }
    $null = Test-ManagerResponse "$api/Bots" 401 @{}
    $settings = Test-ManagerResponse "$api/Settings" 200 $headers
    if ($settings.Result.Name -ne 'Exadious Achievement Manager' -or $settings.Result.Version -ne '1.0.0.0') { throw 'Unexpected plugin identity' }
    if ($settings.Result.Transport -ne 'Loopback') { throw 'Local transport not recognized' }
    foreach ($scheme in 'https','http') {
        $proxyHeaders = $headers + @{'X-Forwarded-For'='192.0.2.10'; 'X-Forwarded-Proto'=$scheme}
        $proxied = Test-ManagerResponse "$api/Settings" 200 $proxyHeaders
        if ($proxied.Result.Transport -ne $scheme) { throw "ASF proxy expected $scheme got $($proxied.Result.Transport)" }
        Write-Host "ASF proxy $scheme verified"
    }
    if ($settings.Result.SteamKit -ne $SteamKit.IsPresent -or $settings.Result.SteamWrites -ne $SteamKit.IsPresent) { throw 'Unexpected capabilities' }
    if (Select-String -Quiet -Pattern 'ERROR.*(SessionHandler|ASFAchievementManager|OnBotSteam)' -Path $log) { throw 'Handler registration failed' }
    $bots = Test-ManagerResponse "$api/Bots" 200 $headers
    if ($bots.Result.Count -ne 2) { throw 'Expected two bots' }
    foreach ($path in 'Games','Dashboard','Games/620/Achievements','Games/620/Statistics','Games/620/Permissions','History','Backups') {
        $null = Test-ManagerResponse "$api/Bots/SmokeA/$path" 409 $headers
    }
    $null = Test-ManagerResponse "$api/Bots/Unknown/History" 404 $headers
    $body = '{"SteamId64":"42","Arguments":[]}'
    $null = Test-ManagerResponse "$api/Bots/SmokeA/Operations/backup" 403 $headers $body
    $null = Test-ManagerResponse "$api/Bots/SmokeA/Games/620/Steam/unlock" 403 $headers $body
    $headers['X-ASFAM-Request'] = '1'
    foreach ($scheme in 'https','http') {
        $proxyHeaders = $headers + @{'X-Forwarded-For'='192.0.2.10'; 'X-Forwarded-Proto'=$scheme}
        foreach ($action in 'unlock','reset','confirm','setstat') {
            $expectedStatus = if ($scheme -eq 'http' -and $action -eq 'setstat') {403} else {409}
            $payload = if ($action -eq 'confirm') {'{"SteamId64":"42","Arguments":["mock"],"Confirm":true}'} else {$body}
            $null = Test-ManagerResponse "$api/Bots/SmokeA/Games/620/Steam/$action" $expectedStatus $proxyHeaders $payload
        }
    }
    $null = Test-ManagerResponse "$api/Bots/SmokeA/Operations/backup" 409 $headers $body
    $null = Test-ManagerResponse "$api/Bots/SmokeA/Games/620/Steam/confirm" 400 $headers $body
    $null = Test-ManagerResponse "$api/Bots/SmokeA/Games/620/Steam/reset" 409 $headers $body
    $cmd = Test-ManagerResponse '/Api/Command' 200 $headers '{"Command":"ach help steam"}'
    if ($cmd.Result -notmatch 'setstat') { throw 'Steam command help missing' }
    $cmd = Test-ManagerResponse '/Api/Command' 200 $headers '{"Command":"ach bots"}'
    if ($cmd.Result -notmatch 'SmokeA' -or $cmd.Result -notmatch 'SmokeB') { throw 'Bot discovery failed' }
    $cmd = Test-ManagerResponse '/Api/Command' 200 $headers '{"Command":"ach bot SmokeB games"}'
    if ($cmd.Result -notmatch '<SmokeB>.*offline') { throw 'Bot selection failed' }
    $schema = Test-ManagerResponse '/swagger/ASF/swagger.json' 200 $headers
    $routes = @($schema.paths.Keys | Where-Object { $_ -like "$api/*" })
    if ($routes.Count -lt 11) { throw "Missing OpenAPI paths: $routes" }
    Write-Host "$($routes.Count) plugin routes verified"
    if ($Browser) {
        $headers.Authentication | node (Join-Path $PSScriptRoot 'web-test.cjs') $base
        if ($LASTEXITCODE -ne 0) { throw 'Browser tests failed' }
    }
} finally {
    if ($process -and !$process.HasExited) { $process.Kill(); $process.WaitForExit() }
    Set-Content $config '{"IPC":false,"Headless":true}'
}
