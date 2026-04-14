using System.Windows;
using System.Windows.Media;

namespace PclViewer.PclSharpExample;

public partial class MainWindow : Window
{
  public MainWindow()
  {
    InitializeComponent();
    Loaded += (_, _) => Viewport.LoadExampleScene();
  }

  private void LoadExample_Click(object sender, RoutedEventArgs e)
  {
    Viewport.LoadExampleScene();
  }

  private void ClearClouds_Click(object sender, RoutedEventArgs e)
  {
    Viewport.ClearClouds();
  }

  private void ResetCamera_Click(object sender, RoutedEventArgs e)
  {
    Viewport.ResetCamera();
  }

  private void OrientationWidgetToggle_OnChanged(object sender, RoutedEventArgs e)
  {
    if (!IsLoaded)
    {
      return;
    }

    Viewport.SetOrientationWidgetVisible(OrientationWidgetToggle.IsChecked == true);
  }
}
