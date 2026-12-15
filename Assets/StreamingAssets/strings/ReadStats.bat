@echo off

REM -B is to prevent generation of __pycache__, see https://github.com/pytest-dev/pytest/issues/200
python.exe -B Statistics.py %1

if "%2"=="--no-pause" goto end
pause
:end