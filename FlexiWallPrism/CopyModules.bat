echo off

IF %1.==. GOTO noParam
:: echo config: %1
set config=%1

IF %2.==. GOTO noDirParam
:: echo origin: %2
set origin=%2

IF %3.==. GOTO noTargetDirParam
:: echo target: %3
set target=%3
GOTO startCopy

:noParam
set config=Release

:noDirParam
set origin=%~dp0

:noTargetDirParam
set target=%origin%\bin\%config%

:startCopy
set source=%origin%..\Modules\%config%*.*
set dest=%target%Modules\

echo Start Copying "%source%" to "%dest%"

XCOPY "%source%" "%dest%" /C /S /D /Y /I

echo Copy finished