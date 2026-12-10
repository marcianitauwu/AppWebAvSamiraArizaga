@echo off
rem ---------------------------------------------------------------------------
rem  PoliMusic - Laboratorio WebAv IIB-02 (REST + XML)
rem  Inicia los dos backends SIN depurar, para poder ejecutar el WebApp
rem  (WebAppPoliMusicV4) como unico proyecto de inicio en Visual Studio.
rem
rem  Uso: doble clic sobre este archivo. Deja las dos ventanas abiertas.
rem  Para detenerlos, cierra cada ventana (o pulsa Ctrl+C en ellas).
rem ---------------------------------------------------------------------------
setlocal
set "IISEXPRESS=C:\Program Files\IIS Express\iisexpress.exe"
set "CONFIG=%~dp0.vs\SlnAppPoliMusic.slnx\config\applicationhost.config"

if not exist "%IISEXPRESS%" (
    echo [ERROR] No se encontro IIS Express en:
    echo         %IISEXPRESS%
    pause
    exit /b 1
)

if not exist "%CONFIG%" (
    echo [ERROR] No se encontro el archivo de configuracion de IIS Express:
    echo         %CONFIG%
    echo Abre la solucion en Visual Studio al menos una vez para generarlo.
    pause
    exit /b 1
)

echo Iniciando backends...
start "PoliMusic REST+XML - puerto 55073" "%IISEXPRESS%" /config:"%CONFIG%" /site:WebApiPoliMusicRestXMLV4
start "PoliMusic SOAP+XML - puerto 61205" "%IISEXPRESS%" /config:"%CONFIG%" /site:WebServicePoliMusicV4

echo.
echo   WebApiPoliMusicRestXMLV4  -^>  http://localhost:55073/api/song
echo   WebServicePoliMusicV4    -^>  http://localhost:61205/WebServiceSong.asmx
echo.
echo Ya puedes ejecutar WebAppPoliMusicV4 (F5) en Visual Studio.
timeout /t 5 >nul
