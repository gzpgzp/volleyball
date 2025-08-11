set LINK_DIR=  ..\VolleyBall_Copy

rmdir %LINK_DIR%
mkdir %LINK_DIR%

rmdir %LINK_DIR%\Assets
rmdir %LINK_DIR%\ProjectSettings
rmdir %LINK_DIR%\Packages

mklink /J %LINK_DIR%\Assets Assets
mklink /J %LINK_DIR%\ProjectSettings ProjectSettings
mklink /J %LINK_DIR%\Packages Packages