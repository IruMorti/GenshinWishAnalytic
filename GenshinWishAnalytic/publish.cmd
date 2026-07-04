dotnet publish -f net9.0-windows10.0.19041.0 -c Release -r win-x64 --self-contained true -p:WindowsPackageType=None -p:UseMonoRuntime=false

pause