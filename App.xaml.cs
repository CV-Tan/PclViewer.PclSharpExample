using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;

namespace PclViewer.PclSharpExample;

public partial class App : Application
{
    ////双显卡（NVIDIA 独显 + 集成显卡）的电脑需要加上以下代码使用独显渲染
    //[DllImport("nvapi64.dll", EntryPoint = "fake")]
    //static extern int LoadNvApi64();

    //[DllImport("nvapi32.dll", EntryPoint = "fake")]
    //static extern int LoadNvApi32();
    //protected override void OnStartup(StartupEventArgs e)
    //{

    //    try
    //    {
    //        if (Environment.Is64BitProcess)
    //        {
    //            LoadNvApi64();
    //        }
    //        else
    //        {
    //            LoadNvApi32();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Debug.WriteLine(ex);
    //    }
    //    base.OnStartup(e);
    //}
}
