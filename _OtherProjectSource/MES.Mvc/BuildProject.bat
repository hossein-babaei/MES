@ECHO OFF

set mainProjectPath=C:\Users\h.babaei\source\repos\MES\MES
set tempProjectPath=D:\IIS\ResourceRepository

copy /Y %mainProjectPath%\Resources\Models\*.resx %tempProjectPath%\Resources

dotnet build %tempProjectPath%

copy /Y %tempProjectPath%\bin\Debug\net5.0\en-us\*.* %mainProjectPath%\en-us
copy /Y %tempProjectPath%\bin\Debug\net5.0\fa-ir\*.* %mainProjectPath%\fa-ir

PAUSE