@echo off
cd /d "%~dp0"
dotnet run --project VisualProgrammingProject -- --demo-admin
if errorlevel 1 pause
