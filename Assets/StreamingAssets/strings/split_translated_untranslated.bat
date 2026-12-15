@echo off
echo ===============
echo NOTE!!!!!!!!!!!
echo ===============
echo By default the .pot file in this directory is not up-to-date, it's worth grabbing the latest from the build machine or rebuilding it yourself from the editor before running this file.
echo .
echo .
echo TO USE: Drag the .po file that you want split on to this batch file. Recommend adding the revision number to the output files when you're done.
echo .
echo Finally: This uses the GNU gettext utilities.. if you don't have those installed, it won't work!
@echo off

set extension=%~x1

cls

if "%extension%"==".po" (
	..\..\..\..\tools\gettext0.23\bin\msgattrib.exe -o %1.translated.po --no-wrap --translated %1
	..\..\..\..\tools\gettext0.23\bin\msgattrib.exe -o %1.untranslated.po --no-wrap --untranslated %1
	python.exe cleanInvalidUntranslated.py %1.untranslated.po
    echo input file: %~n1
) else (
	echo Wrong file!
	if "%extension%"==".pot"	(
		echo Oops! If you're trying to generate delta files, you should drop this into update_from_pot.bat first
	)
)

if "%2"=="--no-pause" goto end
pause
:end