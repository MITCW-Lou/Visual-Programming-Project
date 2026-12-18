@echo off
cd /d "%~dp0"
if exist "work\guna-preview\VisualProgrammingProject.exe" (
    start "" "work\guna-preview\VisualProgrammingProject.exe" --demo-admin
) else (
    dotnet run --project VisualProgrammingProject -- --demo-admin
)
