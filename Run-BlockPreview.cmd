@echo off
cd /d "%~dp0"
dotnet run --project VisualProgrammingProject -c Release -- --demo-admin
