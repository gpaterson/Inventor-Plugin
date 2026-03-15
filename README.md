For an Inventor plug-in ActiveX DLL, you don't define exported functions yourself — Inventor loads your DLL via COM and looks for a class that implements the ApplicationAddInServer interface. The key methods that act as your "entry points" are:

Activate(AddInSiteObject, firstTime) — called when Inventor loads your add-in; this is effectively the main entry point for your code.

Deactivate() — called when Inventor unloads your add-in.

ExecuteCommand(CommandID) — legacy; rarely used today.

Automation property — exposes a COM API object to external programs.

The core class that Inventor expects is commonly named StandardAddInServer (in C#, VB.NET, or C++), and that class must be COM-visible and have a GUID. Inventor discovers and creates an instance of this class when it starts and loads your add-in package.

## Solution structure

```
InventorPlugin.sln
├── InventorPlugin/          — COM DLL loaded by Inventor
│   ├── IInventorPluginApi.cs    COM-visible interface.
│   ├── InventorPluginApi.cs     API implementation.
│   ├── StandardAddInServer.cs   Add-in entry points.
│   └── Properties/AssemblyInfo.cs
└── InventorPluginApp/       — Console program that calls the DLL API.
    └── Program.cs               Main entry point; connects to Inventor and calls API methods.
```

## Plugin DLL (`InventorPlugin`)

`StandardAddInServer` implements the required add-in entry points:

- `Activate(AddInSiteObject, firstTime)` — creates a `Plugin Hello` ribbon button and an `InventorPluginApi` instance.
- `Deactivate()` — releases all COM objects.
- `ExecuteCommand(CommandID)` — legacy stub.
- `Automation` — returns the `InventorPluginApi` instance so external programs can call API methods.

### Exposed API (`IInventorPluginApi`)

| Method | Description |
|--------|-------------|
| `ShowHelloMessage()` | Displays the "Hello from InventorPlugin!" dialog. |
| `GetDocumentCount()` | Returns the number of currently open Inventor documents. |
| `GetApplicationVersion()` | Returns the Inventor version string. |

A `Plugin Hello` ribbon button is also created in `Activate` and placed on common ribbon tabs (**ZeroDoc/Tools**, **Part/Tools**, **Assembly/Tools**, **Drawing/Annotate**). Clicking the button calls `ShowHelloMessage`.

## Main program (`InventorPluginApp`)

`InventorPluginApp.exe` is a console application that:

1. Connects to the running Inventor instance via `Marshal.GetActiveObject("Inventor.Application")`.
2. Looks up the `InventorPlugin` add-in by its GUID.
3. Retrieves the `IInventorPluginApi` object from the add-in's `Automation` property.
4. Calls `GetApplicationVersion`, `GetDocumentCount`, and `ShowHelloMessage`.

## Logging

The add-in writes lightweight runtime logs for startup, ribbon placement attempts, button clicks, and exceptions to:

- `%APPDATA%\InventorPlugin\plugin.log`

## Build and run

1. Build on **Windows** with Inventor installed (required for the `Inventor` COM interop reference).
2. Open `InventorPlugin.sln` and build the solution to produce `InventorPlugin.dll` and `InventorPluginApp.exe`.
3. Copy `InventorPlugin.dll` and `InventorPlugin.addin` into your Inventor AddIns folder (for example: `%APPDATA%\Autodesk\Inventor Addins\`).
4. Start Inventor and enable the add-in from Add-In Manager if needed.
5. Run `InventorPluginApp.exe` — it will connect to the running Inventor instance and call the plugin's API methods.
