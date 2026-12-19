using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HeckerA6GUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await Refresh();
        }

        void Log(string s, Color? c = null)
        {
            TxtLog.Inlines.Add(new System.Windows.Documents.Run(s + "\n")
            {
                Foreground = new SolidColorBrush(c ?? Color.FromRgb(0xE6, 0xE6, 0xE6))
            });
        }

        string MapType(string p)
        {
            if (p.StartsWith("iPhone")) return "iPhone";
            if (p.StartsWith("iPad")) return "iPad";
            if (p.StartsWith("iPod")) return "iPod";
            return "Unknown";
        }

        string MapSupported(string p)
        {
            if (p == "iPhone4,1" || p == "iPod5,1" || p.StartsWith("iPad2,") ||
                p.StartsWith("iPad3,1") || p.StartsWith("iPad3,2") || p.StartsWith("iPad3,3"))
                return "iOS 8, 9";

            if (p.StartsWith("iPhone5,") || p.StartsWith("iPad3,4") ||
                p.StartsWith("iPad3,5") || p.StartsWith("iPad3,6"))
                return "iOS 8, 9, 10";

            return "?";
        }

        string MapImage(string p)
        {
            var b = AppDomain.CurrentDomain.BaseDirectory;
            if (p == "iPhone4,1") return Path.Combine(b, "assets", "iphone4s_black.jpg");
            if (p == "iPhone5,1" || p == "iPhone5,2") return Path.Combine(b, "assets", "iphone5_black.jpg");
            if (p == "iPhone5,3" || p == "iPhone5,4") return Path.Combine(b, "assets", "iphone5c_white.jpg");
            if (p == "iPod5,1") return Path.Combine(b, "assets", "ipod5_white.jpg");
            if (p == "iPad2,5" || p == "iPad2,6" || p == "iPad2,7") return Path.Combine(b, "assets", "ipadmini_black.jpg");
            if (p.StartsWith("iPad2,")) return Path.Combine(b, "assets", "ipad2_white.jpg");
            if (p.StartsWith("iPad3,")) return Path.Combine(b, "assets", "ipad3_black.jpg");
            return "";
        }

        bool IsCompatible(string product, string ios)
        {
            var sup = MapSupported(product);
            if (sup == "?") return false;
            return sup.Contains(ios.Split('.')[0]);
        }

        async Task Refresh()
        {
            TxtLog.Inlines.Clear();
            var dm = new HeckerA6.Services.DeviceManager();
            var dev = await dm.FindAsync();

            if (dev == null)
            {
                TxtModel.Text = TxtType.Text = TxtChip.Text = TxtSupported.Text =
                    TxtIos.Text = TxtUdid.Text = TxtMode.Text = TxtCompat.Text = "-";
                ImgDevice.Source = null;
                Log("no device found", Color.FromRgb(0xF7, 0x76, 0x8E));
                return;
            }

            TxtModel.Text = dev.ProductName;
            TxtType.Text = MapType(dev.ProductName);
            TxtChip.Text = dev.Chip;
            TxtSupported.Text = MapSupported(dev.ProductName);
            TxtIos.Text = dev.IosVersion;
            TxtUdid.Text = dev.Udid;
            TxtMode.Text = dev.Mode;

            var ok = IsCompatible(dev.ProductName, dev.IosVersion);
            TxtCompat.Text = ok ? "OK - supported" : "NO - not supported";
            TxtCompat.Foreground = new SolidColorBrush(ok
                ? Color.FromRgb(0x9E, 0xCE, 0x6A)
                : Color.FromRgb(0xF7, 0x76, 0x8E));

            var img = MapImage(dev.ProductName);
            if (File.Exists(img))
                ImgDevice.Source = new BitmapImage(new Uri(img));
            else
                ImgDevice.Source = null;

            Log("Device: " + dev.ProductName + " (" + dev.Chip + ") - iOS " + dev.IosVersion,
                Color.FromRgb(0x9E, 0xCE, 0x6A));
        }

        async void BtnRefresh_Click(object s, RoutedEventArgs e)
        {
            await Refresh();
        }

        async void BtnStart_Click(object s, RoutedEventArgs e)
        {
            BtnStart.IsEnabled = false;
            TxtLog.Inlines.Clear();
            Log("Running chatploit...", Color.FromRgb(0x9E, 0xCE, 0x6A));

            try
            {
                var engine = new HeckerA6.Services.BypassEngine();
                var dm = new HeckerA6.Services.DeviceManager();
                var dev = await dm.FindAsync();

                if (dev == null)
                {
                    Log("no device", Color.FromRgb(0xF7, 0x76, 0x8E));
                    return;
                }

                engine.ProgressChanged += p => Dispatcher.Invoke(() =>
                    Log("[" + p.Percent.ToString("0") + "%] " + p.Message,
                        Color.FromRgb(0x9E, 0xCE, 0x6A)));

                await engine.RunAsync(dev);
                Log("Done.", Color.FromRgb(0x9E, 0xCE, 0x6A));
            }
            catch (Exception ex)
            {
                Log("ERROR: " + ex.Message, Color.FromRgb(0xF7, 0x76, 0x8E));
            }
            finally
            {
                BtnStart.IsEnabled = true;
            }
        }
    }
}