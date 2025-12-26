# cs-ws1 — HelloWorld (dotnet)

This repository contains a minimal .NET Hello World console app.

Build and run (PowerShell):

```powershell
dotnet build ./src/HelloWorld
dotnet run --project ./src/HelloWorld
# or run Release build
dotnet run --project ./src/HelloWorld -c Release
```

If you want a solution file:

```powershell
dotnet new sln -n cs-ws1
dotnet sln add ./src/HelloWorld/HelloWorld.csproj
```

Run the unit test
```
dotnet test src/HelloWorldApi.Tests/HelloWorldApi.Tests.csproj --verbosity normal
```

Run the server
```
cd c:\dev\cs-ws1\src\HelloWorldApi; dotnet run
```