using MakuTweakerNew.Properties;
using Microsoft.Win32;
using ModernWpf.Controls;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace MakuTweakerNew
{
	// Token: 0x0200000F RID: 15
	public partial class Wallpaper : global::System.Windows.Controls.Page
	{
        private bool isLoaded;
        private MainWindow mw = (MainWindow)Application.Current.MainWindow;

        Dictionary<string, Dictionary<string, string>> basel;
        Dictionary<string, Dictionary<string, string>> wall;

        private static readonly HttpClient client = new HttpClient();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        private const int SPI_SETDESKWALLPAPER = 20;
        private const int SPIF_UPDATEINIFILE = 0x01;
        private const int SPIF_SENDWININICHANGE = 0x02;

        public Wallpaper()
		{
			this.InitializeComponent();
			this.LoadLang(Settings.Default.lang);
			this.isLoaded = true;
		}

		private void LoadLang(string lang)
		{
			string text = Settings.Default.lang ?? "en";
            basel = MainWindow.Localization.LoadLocalization(text, "base");
            wall = MainWindow.Localization.LoadLocalization(text, "wall");
            this.label.Text = wall["main"]["label"];
            this.label2.Text = wall["main"]["label2"];
            this.label3.Text = wall["main"]["label3"];
            this.wallButton.Content = wall["main"]["setWall"];
		}

        public async Task SetWallpaperFromUrlAsync(string url)
        {
            using var client = new HttpClient();
            byte[] imageBytes = await client.GetByteArrayAsync(url);

            string tempPath = Path.Combine(Path.GetTempPath(), System.IO.Path.GetFileName(new Uri(url).AbsolutePath));
            await System.IO.File.WriteAllBytesAsync(tempPath, imageBytes);

            SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, tempPath,
                SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);

            System.IO.File.Delete(tempPath);
        }

        public async Task<string> GetRandomPostImageAsync()
        {
            string url = "https://e621.net/posts.json?limit=50&order=desc";

            if (this.magicTags.Text != "")
            {
                url += $"&tags={Uri.EscapeDataString(this.magicTags.Text)}";
            }

            client.DefaultRequestHeaders.UserAgent.ParseAdd("MakuTweaker/1.0 (by MakuAdarii)");

            var response = await client.GetStringAsync(url);

            using var doc = JsonDocument.Parse(response);
            var posts = doc.RootElement.GetProperty("posts").EnumerateArray().ToList();

            if (posts.Count == 0)
                return null;

            var random = new Random();
            var post = posts[random.Next(posts.Count)];

            if (post.TryGetProperty("file", out var fileObj) &&
                fileObj.TryGetProperty("url", out var fileUrl))
            {
                return fileUrl.GetString();
            }

            return null;
        }

        private async void wallButton_Click(object sender, RoutedEventArgs e)
        {
            this.IsEnabled = false;
            string imgurl = await GetRandomPostImageAsync();
            if (imgurl != null)
            {
                await SetWallpaperFromUrlAsync(imgurl);
            }
            else
            {
                MessageBox.Show(wall["main"]["error"]);
            }
            this.IsEnabled = true;
        }
    }
}
