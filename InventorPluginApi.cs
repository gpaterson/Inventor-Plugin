using System.Runtime.InteropServices;
using System.Windows.Forms;
using Inventor;

namespace InventorPlugin
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.None)]
    [Guid("5C2F8E91-D3A4-4B7C-8E1F-9D6A2B4C8E1F")]
    public class InventorPluginApi : IInventorPluginApi
    {
        private readonly Inventor.Application _inventorApplication;

        public InventorPluginApi(Inventor.Application inventorApplication)
        {
            _inventorApplication = inventorApplication;
        }

        public void ShowHelloMessage()
        {
            MessageBox.Show(
                "Hello from InventorPlugin!",
                "Inventor Plugin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public int GetDocumentCount()
        {
            return _inventorApplication.Documents.Count;
        }

        public string GetApplicationVersion()
        {
            return _inventorApplication.SoftwareVersion.DisplayVersion;
        }
    }
}
