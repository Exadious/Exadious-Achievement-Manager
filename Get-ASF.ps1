$ErrorActionPreference = 'Stop'
$zip = Join-Path $PSScriptRoot 'ASF-generic.zip'
$hostPath = Join-Path $PSScriptRoot '.host'
if (Test-Path $hostPath) { throw 'Existing .host directory. Use a fresh checkout.' }
Invoke-WebRequest 'https://github.com/JustArchiNET/ArchiSteamFarm/releases/download/7.0.0.12/ASF-generic.zip' -OutFile $zip
if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne '54f82576cf49f24eefb4d3046d8c2c2268b3191bc0a1aee8b55d69432b5e53ff') {
    throw 'ASF checksum mismatch'
}
Expand-Archive $zip -DestinationPath $hostPath
