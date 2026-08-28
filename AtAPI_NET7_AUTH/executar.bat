@echo off
setlocal
cd /d "%~dp0AtAPI"
echo ================================================
echo       AtAPI - Banco SENAI - .NET 7
echo ================================================
echo.
echo Encerrando uma instancia antiga do AtAPI, se existir...
taskkill /IM AtAPI.exe /F >nul 2>&1

echo Restaurando pacotes NuGet...
dotnet restore
if errorlevel 1 goto erro

echo.
echo Compilando projeto...
dotnet build
if errorlevel 1 goto erro

echo.
echo Iniciando API em http://localhost:5288 ...
dotnet run --project AtAPI.csproj
goto fim

:erro
echo.
echo ERRO: nao foi possivel restaurar ou compilar o projeto.
pause

:fim
endlocal
