using System.Runtime.InteropServices;
using PclSharp;
using PclSharp.IO;
using PclViewer.WpfControl;

namespace PclViewer.PclSharpExample;

/// <summary>
/// 基于 PclViewer.WpfControl 的点云查看器，支持使用 PclSharp 加载 PCD/PLY 文件。
/// </summary>
public sealed class PclSharpViewport : MultiCloudViewport
{
    /// <summary>
    /// 加载示例场景（覆盖基类方法，使用 PclSharp 加载 PLY 文件）。
    /// </summary>
    public new void LoadExampleScene()
    {
        ClearClouds();
        LoadPcd("./rabbit.pcd");
        ResetCamera();
    }

    /// <summary>
    /// 加载 PCD 格式点云文件。
    /// </summary>
    /// <param name="path">PCD 文件路径</param>
    public void LoadPcd(string path)
    {
        var cloud = new PointCloudOfXYZ();
        using (var reader = new PCDReader())
        {
            reader.Read(path, cloud);
        }
        UploadCloud(cloud);
    }

    /// <summary>
    /// 加载 PLY 格式点云文件。
    /// </summary>
    /// <param name="path">PLY 文件路径</param>
    public void LoadPly(string path)
    {
        var cloud = new PointCloudOfXYZ();
        using (var reader = new PLYReader())
        {
            reader.Read(path, cloud);
        }
        UploadCloud(cloud);
    }

    private void UploadCloud(PointCloudOfXYZ cloud)
    {
        ClearClouds();

        var colors = SetColorBaseAxis('y', cloud);
        var xyzHandle = GCHandle.Alloc(cloud.Points.ToArray(), GCHandleType.Pinned);
        var colorHandle = GCHandle.Alloc(colors, GCHandleType.Pinned);

        try
        {
            AddCloudStrided(
                xyzHandle.AddrOfPinnedObject(),
                cloud.Count,
                16, // sizeof(float) * 4 (x, y, z, padding)
                colorHandle.AddrOfPinnedObject(),
                4,  // sizeof(byte) * 4 (r, g, b, a)
                2.0f);
        }
        finally
        {
            xyzHandle.Free();
            colorHandle.Free();
        }
    }

    private static byte[] SetColorBaseAxis(char axis, PointCloudOfXYZ pointCloud)
    {
        int n = pointCloud.Count;
        byte[] colors = new byte[n * 4];

        double[] minmax = new double[6];
        pointCloud.GetMinMax3D(minmax);

        double xRange = minmax[1] - minmax[0];
        double yRange = minmax[3] - minmax[2];
        double zRange = minmax[5] - minmax[4];

        double xHalf = Math.Max(xRange * 0.5, 1e-6);
        double yHalf = Math.Max(yRange * 0.5, 1e-6);
        double zHalf = Math.Max(zRange * 0.5, 1e-6);

        for (int i = 0; i < n; i++)
        {
            double val = 0, min = 0, half = 1;

            if (axis == 'x')
            {
                val = pointCloud.Points[i].X;
                min = minmax[0];
                half = xHalf;
            }
            else if (axis == 'y')
            {
                val = pointCloud.Points[i].Y;
                min = minmax[2];
                half = yHalf;
            }
            else if (axis == 'z')
            {
                val = pointCloud.Points[i].Z;
                min = minmax[4];
                half = zHalf;
            }

            float r, g, b;

            double norm = val - min;

            if (norm > half)
            {
                double t = (norm - half) / half;
                r = (float)t;
                g = (float)(1 - t);
                b = 0f;
            }
            else
            {
                double t = norm / half;
                r = 0f;
                g = (float)t;
                b = (float)(1 - t);
            }

            int idx = i * 4;
            colors[idx] = (byte)(Math.Clamp(r, 0f, 1f) * 255f);
            colors[idx + 1] = (byte)(Math.Clamp(g, 0f, 1f) * 255f);
            colors[idx + 2] = (byte)(Math.Clamp(b, 0f, 1f) * 255f);
            colors[idx + 3] = 255;
        }

        return colors;
    }
}