using System;
using System.Runtime.InteropServices;
using Inventor;
using InventorPlugin;

namespace InventorPluginApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Connecting to Inventor...");
                Inventor.Application inventorApp =
                    (Inventor.Application)Marshal.GetActiveObject("Inventor.Application");
                Console.WriteLine("Connected to Inventor " +
                    inventorApp.SoftwareVersion.DisplayVersion);

                ApplicationAddIn addIn =
                    inventorApp.ApplicationAddIns.ItemById["{4D7B730F-0C52-45F7-B2D4-A089F7E44D4B}"];

                IInventorPluginApi api = (IInventorPluginApi)addIn.Automation;

                Console.WriteLine("Inventor version : " + api.GetApplicationVersion());
                Console.WriteLine("Open documents  : " + api.GetDocumentCount());
                api.ShowHelloMessage();
            }
            catch (COMException ex)
            {
                Console.WriteLine("Inventor is not running. " +
                    "Start Inventor with the plugin loaded first.");
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
