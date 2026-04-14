using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;

namespace PclViewer.PclSharpExample;

public partial class App : Application
{
    [DllImport("nvapi64.dll", EntryPoint = "fake")]
    static extern int LoadNvApi64();

    [DllImport("nvapi32.dll", EntryPoint = "fake")]
    static extern int LoadNvApi32();
    protected override void OnStartup(StartupEventArgs e)
    {

        try
        {
            if (Environment.Is64BitProcess)
            {
                LoadNvApi64();
            }
            else
            {
                LoadNvApi32();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
        base.OnStartup(e);
    }
}
