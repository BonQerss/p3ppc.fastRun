# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

Remove-Item "$env:RELOADEDIIMODS/p3ppc.fastRun/*" -Force -Recurse
dotnet publish "./p3ppc.fastRun.csproj" -c Release -o "$env:RELOADEDIIMODS/p3ppc.fastRun" /p:OutputPath="./bin/Release" /p:ReloadedILLink="true"

# Restore Working Directory
Pop-Location