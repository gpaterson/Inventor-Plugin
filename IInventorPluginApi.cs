using System.Runtime.InteropServices;

namespace InventorPlugin
{
    [ComVisible(true)]
    [Guid("8B3A4D72-F1C2-4E8A-9B5D-2C1E6F3A7D9B")]
    public interface IInventorPluginApi
    {
        void ShowHelloMessage();
        int GetDocumentCount();
        string GetApplicationVersion();
    }
}
