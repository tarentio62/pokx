using AForge.Imaging;
using AForge.Imaging.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PokX
{
    public static class ComInterface
    {
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private const uint WM_GETTEXT = 0x000D;

        delegate bool EnumThreadDelegate(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder title, int size);


        [DllImport("user32.dll")]
        static extern bool EnumThreadWindows(int dwThreadId, EnumThreadDelegate lpfn,
            IntPtr lParam);

        static IEnumerable<IntPtr> EnumerateProcessWindowHandles(int processId)
        {
            var handles = new List<IntPtr>();

            foreach (ProcessThread thread in Process.GetProcessById(processId).Threads)
                EnumThreadWindows(thread.Id,
                    (hWnd, lParam) => { handles.Add(hWnd); return true; }, IntPtr.Zero);

            return handles;
        }
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);


        public static void ResizeScreenTables(IntPtr handle)
        {
            MoveWindow(handle, 0, 0, 1200, 800, true);

        }
        public static List<Bitmap> GetScreenOfTables(string folderPath = null)
        {
            List<Bitmap> screens = new List<Bitmap>();
            foreach (var handle in EnumerateProcessWindowHandles(
   Process.GetProcesses().First(p => p.ProcessName.Contains("Winamax")).Id))
            {

                StringBuilder title = new StringBuilder(256);
                GetWindowText(handle, title, 256);

                if (!title.ToString().Contains("Play money"))
                    continue;

                RECT srcRect;
                ResizeScreenTables(handle);
                if (GetWindowRect(handle, out srcRect))
                {
                  
                    int width = srcRect.Right - srcRect.Left;
                    int height = srcRect.Bottom - srcRect.Top;

                    if (width == 0 || height == 0)
                        continue;
                    Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                    Graphics screenG = Graphics.FromImage(bmp);

                    try
                    {


                        screenG.CopyFromScreen(srcRect.Left, srcRect.Top,
                                0, 0, new Size(width, height),
                                CopyPixelOperation.SourceCopy);

                        screens.Add(bmp);
                        if (folderPath != null)
                            bmp.Save(folderPath + "\\" + Guid.NewGuid() + ".png", ImageFormat.Png);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        screenG.Dispose();
                  
                    }
                }
            }
            return screens;

        }

        public static Bitmap ConvertToFormat(this Bitmap image, PixelFormat format)
        {
            Bitmap copy = new Bitmap(image.Width, image.Height, format);
            using (Graphics gr = Graphics.FromImage(copy))
            {
                gr.DrawImage(image, new Rectangle(0, 0, copy.Width, copy.Height));
            }
            return copy;
        }

        public static bool Contains(this Bitmap template, Bitmap bmp)
        {

            var template2 = template.ConvertToFormat(System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            var bmp2 = bmp.ConvertToFormat(System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            const Int32 divisor = 4;
            const Int32 epsilon = 10;

            ExhaustiveTemplateMatching etm = new ExhaustiveTemplateMatching(0.92f);

            TemplateMatch[] tm = etm.ProcessImage(
                new ResizeNearestNeighbor(template2.Width / divisor, template2.Height / divisor).Apply(template2),
                new ResizeNearestNeighbor(bmp2.Width / divisor, bmp2.Height / divisor).Apply(bmp2)
                );

            if (tm.Length == 1)
            {
                Rectangle tempRect = tm[0].Rectangle;
             
                if (Math.Abs(bmp2.Width / divisor - tempRect.Width) < epsilon
                    &&
                    Math.Abs(bmp2.Height / divisor - tempRect.Height) < epsilon)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
