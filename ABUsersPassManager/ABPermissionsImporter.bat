@echo off

rem load config
call ABPermissionsImporter.config.bat

rem run backup
..\ABTools\ABPermissionsImporter\ABPermissionsImporter.exe -i="%dbhostname%" -d="%dbname%" -u="%dbusername%" -p="%dbpassword%" -s="%syncremote%" -a="%addallowall%" -g="%addallowgroups%" -f="%filename%"

exit
