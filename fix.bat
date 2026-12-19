@echo off
chcp 65001 >nul
set OUT=C:\HeckerA6GUI\MainWindow.xaml.cs

> "%OUT%" echo using System;
>> "%OUT%" echo using System.IO;
>> "%OUT%" echo using System.Threading.Tasks;
>> "%OUT%" echo using System.Windows;
>> "%OUT%" echo using System.Windows.Media;
>> "%OUT%" echo using System.Windows.Media.Imaging;
>> "%OUT%" echo namespace HeckerA6GUI {
>> "%OUT%" echo   public partial class MainWindow : Window {
>> "%OUT%" echo     public MainWindow() {
>> "%OUT%" echo       InitializeComponent();
>> "%OUT%" echo       Loaded += async (_,_) => await Refresh();
>> "%OUT%" echo     }
>> "%OUT%" echo     void Log(string s, Color? c=null) {
>> "%OUT%" echo       TxtLog.Inlines.Add(new System.Windows.Documents.Run(s + "\n") { Foreground = new SolidColorBrush(c ?? Color.FromRgb(0xE6,0xE6,0xE6)) });
>> "%OUT%" echo     }
>> "%OUT%" echo     string MapType(string p) {
>> "%OUT%" echo       if (p.StartsWith("iPhone")) return "iPhone";
>> "%OUT%" echo       if (p.StartsWith("iPad")) return "iPad";
>> "%OUT%" echo       if (p.StartsWith("iPod")) return "iPod";
>> "%OUT%" echo       return "Unknown";
>> "%OUT%" echo     }
>> "%OUT%" echo     string MapSupported(string p) {
>> "%OUT%" echo       if (p=="iPhone4,1" || p=="iPod5,1" || p.StartsWith("iPad2,") || p.StartsWith("iPad3,1") || p.StartsWith("iPad3,2") || p.StartsWith("iPad3,3")) return "iOS 8, 9";
>> "%OUT%" echo       if (p.StartsWith("iPhone5,") || p.StartsWith("iPad3,4") || p.StartsWith("iPad3,5") || p.StartsWith("iPad3,6")) return "iOS 8, 9, 10";
>> "%OUT%" echo       return "?";
>> "%OUT%" echo     }
>> "%OUT%" echo     string MapImage(string p) {
>> "%OUT%" echo       var b = AppDomain.CurrentDomain.BaseDirectory;
>> "%OUT%" echo       if (p=="iPhone4,1") return Path.Combine(b,"assets","iphone4s_black.jpg");
>> "%OUT%" echo       if (p=="iPhone5,1" || p=="iPhone5,2") return Path.Combine(b,"assets","iphone5_black.jpg");
>> "%OUT%" echo       if (p=="iPhone5,3" || p=="iPhone5,4") return Path.Combine(b,"assets","iphone5c_white.jpg");
>> "%OUT%" echo       if (p=="iPod5,1") return Path.Combine(b,"assets","ipod5_white.jpg");
>> "%OUT%" echo       if (p=="iPad2,5" || p=="iPad2,6" || p=="iPad2,7") return Path.Combine(b,"assets","ipadmini_black.jpg");
>> "%OUT%" echo       if (p.StartsWith("iPad2,")) return Path.Combine(b,"assets","ipad2_white.jpg");
>> "%OUT%" echo       if (p.StartsWith("iPad3,")) return Path.Combine(b,"assets","ipad3_black.jpg");
>> "%OUT%" echo       return "";
>> "%OUT%" echo     }
>> "%OUT%" echo     bool IsCompatible(string product, string ios) {
>> "%OUT%" echo       var sup = MapSupported(product);
>> "%OUT%" echo       if (sup=="?") return false;
>> "%OUT%" echo       return sup.Contains(ios.Split('.')[0]);
>> "%OUT%" echo     }
>> "%OUT%" echo     async Task Refresh() {
>> "%OUT%" echo       TxtLog.Inlines.Clear();
>> "%OUT%" echo       var dm = new HeckerA6.Services.DeviceManager();
>> "%OUT%" echo       var dev = await dm.FindAsync();
>> "%OUT%" echo       if (dev==null) { TxtModel.Text=TxtType.Text=TxtChip.Text=TxtSupported.Text=TxtIos.Text=TxtUdid.Text=TxtMode.Text=TxtCompat.Text="-"; ImgDevice.Source=null; Log("no device found", Color.FromRgb(0xF7,0x76,0x8E)); return; }
>> "%OUT%" echo       TxtModel.Text=dev.ProductName;
>> "%OUT%" echo       TxtType.Text=MapType(dev.ProductName);
>> "%OUT%" echo       TxtChip.Text=dev.Chip;
>> "%OUT%" echo       TxtSupported.Text=MapSupported(dev.ProductName);
>> "%OUT%" echo       TxtIos.Text=dev.IosVersion;
>> "%OUT%" echo       TxtUdid.Text=dev.Udid;
>> "%OUT%" echo       TxtMode.Text=dev.Mode;
>> "%OUT%" echo       var ok = IsCompatible(dev.ProductName, dev.IosVersion);
>> "%OUT%" echo       TxtCompat.Text = ok ? "OK - supported" : "NO - not supported";
>> "%OUT%" echo       TxtCompat.Foreground = new SolidColorBrush(ok ? Color.FromRgb(0x9E,0xCE,0x6A) : Color.FromRgb(0xF7,0x76,0x8E));
>> "%OUT%" echo       var img = MapImage(dev.ProductName);
>> "%OUT%" echo       if (File.Exists(img)) { ImgDevice.Source = new BitmapImage(new Uri(img)); } else { ImgDevice.Source=null; }
>> "%OUT%" echo       Log("Device: " + dev.ProductName + " (" + dev.Chip + ") - iOS " + dev.IosVersion, Color.FromRgb(0x9E,0xCE,0x6A));
>> "%OUT%" echo     }
>> "%OUT%" echo     async void BtnRefresh_Click(object s, RoutedEventArgs e) { await Refresh(); }
>> "%OUT%" echo     async void BtnStart_Click(object s, RoutedEventArgs e) {
>> "%OUT%" echo       BtnStart.IsEnabled=false;
>> "%OUT%" echo       TxtLog.Inlines.Clear();
>> "%OUT%" echo       Log("Running chatploit...", Color.FromRgb(0x9E,0xCE,0x6A));
>> "%OUT%" echo       try {
>> "%OUT%" echo         var engine = new HeckerA6.Services.BypassEngine();
>> "%OUT%" echo         var dm = new HeckerA6.Services.DeviceManager();
>> "%OUT%" echo         var dev = await dm.FindAsync();
>> "%OUT%" echo         if (dev==null) { Log("no device", Color.FromRgb(0xF7,0x76,0x8E)); return; }
>> "%OUT%" echo         engine.ProgressChanged += p => Dispatcher.Invoke(() => Log("[" + p.Percent.ToString("0") + "%] " + p.Message, Color.FromRgb(0x9E,0xCE,0x6A)));
>> "%OUT%" echo         await engine.RunAsync(dev);
>> "%OUT%" echo         Log("Done.", Color.FromRgb(0x9E,0xCE,0x6A));
>> "%OUT%" echo       } catch(Exception ex) { Log("ERROR: " + ex.Message, Color.FromRgb(0xF7,0x76,0x8E)); }
>> "%OUT%" echo       finally { BtnStart.IsEnabled=true; }
>> "%OUT%" echo     }
>> "%OUT%" echo   }
>> "%OUT%" echo }
echo Done. File created at %OUT%
pause