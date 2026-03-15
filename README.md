For an Inventor plug-in ActiveX DLL, you don’t define exported functions yourself — Inventor loads your DLL via COM and looks for a class that implements the ApplicationAddInServer interface. The key methods that act as your “entry points” are:

Activate(AddInSiteObject, firstTime) — called when Inventor loads your add-in; this is effectively the main entry point for your code.

Deactivate() — called when Inventor unloads your add-in.

ExecuteCommand(CommandID) — legacy; rarely used today.

Automation property — for exposing a COM API to other code; optional/rarely used.

The core class that Inventor expects is commonly named StandardAddInServer (in C#, VB.NET, or C++), and that class must be COM-visible and have a GUID. Inventor discovers and creates an instance of this class when it starts and loads your add-in package.

## Barebones scaffold generated

This workspace now includes a minimal C# Inventor add-in scaffold:

- `InventorPlugin.csproj`
- `StandardAddInServer.cs`
- `Properties/AssemblyInfo.cs`
- `InventorPlugin.addin`

`StandardAddInServer` implements the required entry points:

- `Activate(AddInSiteObject, firstTime)`
- `Deactivate()`
- `ExecuteCommand(CommandID)`
- `Automation`

It also now includes a tiny command example:

- A `Plugin Hello` button definition is created in `Activate`.
- The add-in attempts to place it on common ribbon/tab targets in this order: **ZeroDoc/Tools**, **Part/Tools**, **Assembly/Tools**, **Drawing/Annotate**.
- Clicking the button shows a simple “Hello from InventorPlugin!” message.

## Logging

The add-in writes lightweight runtime logs for startup, ribbon placement attempts, button clicks, and exceptions to:

- `%APPDATA%\InventorPlugin\plugin.log`

## Build and load

The project targets `net8.0-windows` and uses the [`Autodesk.Inventor.Sdk`](https://www.nuget.org/packages/Autodesk.Inventor.Sdk) NuGet package to provide the Inventor interop assembly. No local Inventor installation is required to build.

### CI (GitHub Actions)

Every push and pull request to `main` triggers the `Build` workflow (`.github/workflows/build.yml`), which:

1. Restores NuGet packages.
2. Builds in Release configuration on `windows-latest`.
3. Uploads `InventorPlugin.dll` as a downloadable build artifact.

### Local build

```
dotnet build --configuration Release
```

The output DLL is written to `bin\Release\net8.0-windows\InventorPlugin.dll`.

### Load into Inventor

1. Copy `InventorPlugin.dll` and `InventorPlugin.addin` into your Inventor AddIns folder (for example: `%APPDATA%\Autodesk\Inventor Addins\`).
2. Start Inventor and enable the add-in from Add-In Manager if needed.
