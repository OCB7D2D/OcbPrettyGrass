@echo off

SET NAME=OcbPrettyGrass

if not exist build\ (
  mkdir build
)
if not exist build\ exit /B 1

if exist build\%NAME%\ (
  echo remove existing directory
  rmdir build\%NAME% /S /Q
)
if exist build\%NAME%\ exit /B 1

mkdir build\%NAME%
if not exist build\%NAME%\ exit /B 1

SET VERSION=snapshot

if not "%1"=="" (
  SET VERSION=%1
)

echo create %VERSION%

xcopy *.dll build\%NAME%\
if errorlevel 1 exit /B %ERRORLEVEL%
xcopy README.md build\%NAME%\
if errorlevel 1 exit /B %ERRORLEVEL%
xcopy ModInfo.xml build\%NAME%\
if errorlevel 1 exit /B %ERRORLEVEL%
if exist Config\ xcopy Config build\%NAME%\Config\ /S
if exist Config\ if errorlevel 1 exit /B %ERRORLEVEL%
xcopy Resources build\%NAME%\Resources\ /S
if errorlevel 1 exit /B %ERRORLEVEL%
if exist UIAtlases\ xcopy UIAtlases build\%NAME%\UIAtlases\ /S
if exist UIAtlases\ if errorlevel 1 exit /B %ERRORLEVEL%

cd build
echo Packaging %NAME%-%VERSION%-V3.4.zip
powershell Compress-Archive %NAME% %NAME%-%VERSION%-V3.4.zip -Force -ErrorAction Stop
SET RV=%ERRORLEVEL%
cd ..

if not defined CI pause
exit /B %RV%
