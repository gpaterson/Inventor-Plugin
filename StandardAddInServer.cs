using System;
using System.IO;
using System.Runtime.InteropServices;
using Inventor;
using System.Windows.Forms;

namespace InventorPlugin
{
    [Guid("4d7b730f-0c52-45f7-b2d4-a089f7e44d4b")]
    [ProgId("InventorPlugin.StandardAddInServer")]
    [ComVisible(true)]
    public class StandardAddInServer : ApplicationAddInServer
    {
        private const string ClientId = "{4D7B730F-0C52-45F7-B2D4-A089F7E44D4B}";
        private const string CommandInternalName = "InventorPlugin:HelloCommand";
        private const string PanelInternalName = "InventorPlugin:Panel";
        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "InventorPlugin");
        private static readonly string LogPath = Path.Combine(LogDirectory, "plugin.log");

        private Inventor.Application _inventorApplication;
        private InventorPluginApi _api;
        private ButtonDefinition _helloButton;
        private RibbonPanel _helloPanel;

        public void Activate(ApplicationAddInSite addInSiteObject, bool firstTime)
        {
            _inventorApplication = addInSiteObject.Application;
            _api = new InventorPluginApi(_inventorApplication);
            LogInfo("Activate called.");
            CreateHelloButton();
        }

        public void Deactivate()
        {
            if (_helloButton != null)
            {
                _helloButton.OnExecute -= OnHelloButtonExecute;
            }

            if (_helloPanel != null)
            {
                Marshal.ReleaseComObject(_helloPanel);
                _helloPanel = null;
            }

            if (_helloButton != null)
            {
                Marshal.ReleaseComObject(_helloButton);
                _helloButton = null;
            }

            if (_inventorApplication != null)
            {
                Marshal.ReleaseComObject(_inventorApplication);
                _inventorApplication = null;
            }

            _api = null;
            LogInfo("Deactivate called.");

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        public void ExecuteCommand(int commandID)
        {
        }

        public object Automation => _api;

        private void CreateHelloButton()
        {
            if (_inventorApplication == null)
            {
                LogInfo("Inventor application reference is null; skipping button creation.");
                return;
            }

            ControlDefinitions controlDefinitions = _inventorApplication.CommandManager.ControlDefinitions;

            try
            {
                _helloButton = (ButtonDefinition)controlDefinitions[CommandInternalName];
                LogInfo("Reused existing hello button definition.");
            }
            catch
            {
                _helloButton = controlDefinitions.AddButtonDefinition(
                    "Plugin Hello",
                    CommandInternalName,
                    CommandTypesEnum.kQueryOnlyCmdType,
                    ClientId,
                    "Shows a hello message.",
                    "Plugin Hello",
                    Type.Missing,
                    Type.Missing);
                LogInfo("Created hello button definition.");
            }

            _helloButton.OnExecute += OnHelloButtonExecute;
            LogInfo("Subscribed hello button execute handler.");

            bool placed =
                TryAddButtonToRibbonTab("ZeroDoc", "id_TabTools") ||
                TryAddButtonToRibbonTab("Part", "id_TabTools") ||
                TryAddButtonToRibbonTab("Assembly", "id_TabTools") ||
                TryAddButtonToRibbonTab("Drawing", "id_TabAnnotate");

            if (!placed)
            {
                LogInfo("Could not place hello button on known ribbon tabs.");
            }
        }

        private bool TryAddButtonToRibbonTab(string ribbonInternalName, string tabInternalName)
        {
            try
            {
                Ribbon ribbon = _inventorApplication.UserInterfaceManager.Ribbons[ribbonInternalName];
                RibbonTab tab = ribbon.RibbonTabs[tabInternalName];

                try
                {
                    _helloPanel = tab.RibbonPanels[PanelInternalName];
                }
                catch
                {
                    _helloPanel = tab.RibbonPanels.Add("Inventor Plugin", PanelInternalName, ClientId);
                }

                bool buttonExists = false;
                foreach (CommandControl control in _helloPanel.CommandControls)
                {
                    if (control.InternalName == CommandInternalName)
                    {
                        buttonExists = true;
                        Marshal.ReleaseComObject(control);
                        break;
                    }

                    Marshal.ReleaseComObject(control);
                }

                if (!buttonExists)
                {
                    _helloPanel.CommandControls.AddButton(_helloButton, true, true, Type.Missing, false);
                    LogInfo("Added hello button to " + ribbonInternalName + "/" + tabInternalName + ".");
                }
                else
                {
                    LogInfo("Hello button already present on " + ribbonInternalName + "/" + tabInternalName + ".");
                }

                Marshal.ReleaseComObject(tab);
                Marshal.ReleaseComObject(ribbon);
                return true;
            }
            catch (Exception ex)
            {
                LogError("Failed adding button to " + ribbonInternalName + "/" + tabInternalName + ".", ex);
                return false;
            }
        }

        private void OnHelloButtonExecute(NameValueMap context)
        {
            LogInfo("Hello button clicked.");
            MessageBox.Show(
                "Hello from InventorPlugin!",
                "Inventor Plugin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        private static void LogError(string message, Exception exception)
        {
            WriteLog("ERROR", message + " " + exception.Message);
        }

        private static void WriteLog(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(
                    LogPath,
                    DateTime.UtcNow.ToString("o") + " [" + level + "] " + message + Environment.NewLine);
            }
            catch
            {
            }
        }
    }
}
