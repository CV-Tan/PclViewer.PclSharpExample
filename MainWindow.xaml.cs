using System.Windows;
using System.Windows.Controls;
using HalconDotNet;

namespace PclViewer.PclSharpExample;

/// <summary>
/// 主窗口 - 提供 Halcon 和 PclSharp 点云加载演示
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Halcon 点云演示 - 单色模式（绿色）
    /// </summary>
    private void LoadHalconMono_Click(object sender, RoutedEventArgs e)
    {
        HTuple? objectModel3D = null;
        HTuple? pointsX = null, pointsY = null, pointsZ = null;
        
        try
        {
            // 使用 Halcon 加载 PLY 文件
            objectModel3D = LoadPointCloudWithHalcon("./halcon.ply");
            
            // 获取点云坐标参数
            HOperatorSet.GetObjectModel3dParams(objectModel3D, "point_coord_x", out pointsX);
            HOperatorSet.GetObjectModel3dParams(objectModel3D, "point_coord_y", out pointsY);
            HOperatorSet.GetObjectModel3dParams(objectModel3D, "point_coord_z", out pointsZ);

            int pointCount = pointsX.Length;
            float[] xyz = new float[pointCount * 3];
            
            // 转换点云数据为 float 数组
            for (int i = 0; i < pointCount; i++)
            {
                xyz[i * 3 + 0] = pointsX[i].F;
                xyz[i * 3 + 1] = pointsY[i].F;
                xyz[i * 3 + 2] = pointsZ[i].F;
            }

            // 设置统一颜色（绿色）- ARGB 格式: A=255, R=0, G=255, B=0
            uint[] rgba = new uint[1];
            rgba[0] = ((uint)255 << 24) | ((uint)0 << 16) | ((uint)255 << 8) | (uint)0;
            
            // 添加到视图
            Viewport.ClearClouds();
            Viewport.AddCloudXYZRGBA(xyz, rgba, pointCount, pointSize: 2.0f);
            Viewport.ResetCamera();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Halcon 点云加载失败: {ex.Message}", "错误", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            pointsX?.Dispose();
            pointsY?.Dispose();
            pointsZ?.Dispose();
            objectModel3D?.Dispose();
        }
    }

    /// <summary>
    /// Halcon 点云演示 - 按高度着色（蓝→绿→黄→红渐变）
    /// </summary>
    private void LoadHalconHeightColor_Click(object sender, RoutedEventArgs e)
    {
        HTuple? objectModel3D = null;
        HTuple? pointsX = null, pointsY = null, pointsZ = null;
        HTuple? zMin = null, zMax = null;
        
        try
        {
            // 使用 Halcon 加载 PLY 文件
            objectModel3D = LoadPointCloudWithHalcon("./halcon.ply");
            
            // 获取点云坐标参数
            HOperatorSet.GetObjectModel3dParams(objectModel3D, "point_coord_x", out pointsX);
            HOperatorSet.GetObjectModel3dParams(objectModel3D, "point_coord_y", out pointsY);
            HOperatorSet.GetObjectModel3dParams(objectModel3D, "point_coord_z", out pointsZ);

            // 获取 Z 值的最大最小值
            HOperatorSet.TupleMin(pointsZ, out zMin);
            HOperatorSet.TupleMax(pointsZ, out zMax);

            int pointCount = pointsX.Length;
            float[] xyz = new float[pointCount * 3];
            uint[] rgba = new uint[pointCount];
            
            double minZ = zMin.D;
            double maxZ = zMax.D;
            double range = maxZ - minZ;
            if (range < 1e-6) range = 1; // 避免除零

            // 为每个点计算颜色并转换坐标
            for (int i = 0; i < pointCount; i++)
            {
                xyz[i * 3 + 0] = pointsX[i].F;
                xyz[i * 3 + 1] = pointsY[i].F;
                xyz[i * 3 + 2] = pointsZ[i].F;

                // 计算归一化高度 (0-1)
                double t = (pointsZ[i].D - minZ) / range;
                
                // 根据高度计算颜色：蓝(低) → 青 → 绿 → 黄 → 红(高)
                byte r, g, b;
                if (t < 0.25)
                {
                    // 蓝 → 青
                    r = 0;
                    g = (byte)(t / 0.25 * 255);
                    b = 255;
                }
                else if (t < 0.5)
                {
                    // 青 → 绿
                    r = 0;
                    g = 255;
                    b = (byte)((1 - (t - 0.25) / 0.25) * 255);
                }
                else if (t < 0.75)
                {
                    // 绿 → 黄
                    r = (byte)((t - 0.5) / 0.25 * 255);
                    g = 255;
                    b = 0;
                }
                else
                {
                    // 黄 → 红
                    r = 255;
                    g = (byte)((1 - (t - 0.75) / 0.25) * 255);
                    b = 0;
                }

                // ARGB 格式
                rgba[i] = ((uint)255 << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
            }
            
            // 添加到视图
            Viewport.ClearClouds();
            Viewport.AddCloudXYZRGBA(xyz, rgba, pointCount, pointSize: 2.0f);
            Viewport.ResetCamera();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Halcon 点云加载失败: {ex.Message}", "错误", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            zMin?.Dispose();
            zMax?.Dispose();
            pointsX?.Dispose();
            pointsY?.Dispose();
            pointsZ?.Dispose();
            objectModel3D?.Dispose();
        }
    }

    /// <summary>
    /// PCD 点云演示 - 加载 rabbit.pcd 文件并使用 PclSharp 处理
    /// </summary>
    private void LoadPcdDemo_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Viewport.LoadPcd("./rabbit.pcd");
            Viewport.ResetCamera();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"PCD 点云加载失败: {ex.Message}", "错误", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// 使用 Halcon 加载 3D 点云文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>Halcon 3D 对象句柄</returns>
    private HTuple? LoadPointCloudWithHalcon(string filePath)
    {
        if (!System.IO.File.Exists(filePath))
            throw new Exception($"文件不存在: {filePath}");

        HTuple? objectModel3D = null;
        HTuple? status = null;
        
        try
        {
            HOperatorSet.ReadObjectModel3d(filePath, "mm", new HTuple(), new HTuple(),
                                            out objectModel3D, out status);
        }
        finally
        {
            status?.Dispose();
        }
        
        return objectModel3D;
    }

    /// <summary>
    /// 清除所有点云
    /// </summary>
    private void ClearClouds_Click(object sender, RoutedEventArgs e)
    {
        Viewport.ClearClouds();
    }

    /// <summary>
    /// 重置相机视角
    /// </summary>
    private void ResetCamera_Click(object sender, RoutedEventArgs e)
    {
        Viewport.ResetCamera();
    }

    /// <summary>
    /// 坐标轴显示开关
    /// </summary>
    private void OrientationWidgetToggle_OnChanged(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded)
            return;

        Viewport.SetOrientationWidgetVisible(OrientationWidgetToggle.IsChecked == true);
    }
}
