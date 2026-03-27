using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Forms;
using System.Net;
using static System.Net.WebRequestMethods;
using static System.Web.HttpUtility;
using System.Web;

namespace Ultimate_VideoDownloader
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
        public static WebClient webClient = new WebClient();
        string username = Environment.UserName;

        List<Video> videos = new List<Video>();
        Video selectedVideo = null;

        public MainWindow()
        {
            InitializeComponent();
            header_closeButton.Click += new RoutedEventHandler(header_closeButton_Click);
            header_minimizeButton.Click += new RoutedEventHandler(header_minimizeButton_Click);

            buttonSelectFolder.Click += new RoutedEventHandler(buttonSelectFolder_Click);
            buttonGoToFolder.Click += new RoutedEventHandler(buttonGoToFolder_Click);
            buttonDownload.Click += new RoutedEventHandler(buttonDownload_Click);

            textboxLink.TextChanged += new TextChangedEventHandler(textboxLink_TextChanged);
            textboxPath.Text = $"C:\\Users\\{username}\\Videos";
            folderBrowserDialog.SelectedPath = $"C:\\Users\\{username}\\Videos";
        }

        // Header buttons

        private void header_closeButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void header_minimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void buttonSelectFolder_Click(object sender, RoutedEventArgs e)
        {
            if(folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textboxPath.Text = folderBrowserDialog.SelectedPath;
            }
        }
        private void buttonGoToFolder_Click(object sender,  RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(folderBrowserDialog.SelectedPath);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                System.Windows.MessageBox.Show("Указанная папка не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (System.InvalidOperationException)
            {
                System.Windows.Forms.MessageBox.Show("Путь папки не указан.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textboxLink_TextChanged(object sender, TextChangedEventArgs e)
        {
            string link = textboxLink.Text;
            if (link.Contains("youtube.com") || link.Contains("youtu.be"))
            {
                Video video = new VideoYouTube(link);
                videos.Add(video);
                selectedVideo = videos[videos.Count - 1];
                imageThumbnail.Source = selectedVideo.GetVideoThumbnail();
                listviewVideos.Items.Add(link);

                textboxLink.Clear();
            }


            /*
            if(link.Contains("youtube.com") || link.Contains("youtu.be"))
            {
                Uri uri = new Uri(link);
                string id = HttpUtility.ParseQueryString(uri.Query).Get("v");
                string previewUrl = $"https://img.youtube.com/vi/{id}/mqdefault.jpg";

                var img = webClient.DownloadData(previewUrl);
                System.IO.File.WriteAllBytes($"temp/pic{id}.jpg", img);
                Uri imgUri = new Uri(AppDomain.CurrentDomain.BaseDirectory + $"temp/pic{id}.jpg", UriKind.RelativeOrAbsolute);
                imageThumbnail.Source = BitmapFrame.Create(imgUri);
            }
            */
                /*
                if(true)
                {
                    string videoID = "QLGaAMdAIOI";
                    string previewUrl = "https://img.youtube.com/vi/QLGaAMdAIOI/sddefault.jpg";

                    var img = webClient.DownloadData(previewUrl);
                    System.IO.File.WriteAllBytes("temp/pic.jpg", img);
                    Uri uri = new Uri(AppDomain.CurrentDomain.BaseDirectory + "temp/pic.jpg", UriKind.RelativeOrAbsolute);
                    imageThumbnail.Source = BitmapFrame.Create(uri);
                }*/
        }

        private void buttonDownload_Click(object sender, RoutedEventArgs e)
        {
            foreach (var video in videos)
            {
                video.Download();
            }
        }





        private void ParseYoutubeLink(string url)
        {
            if(!url.StartsWith("http://"))
            {
                url = "http://" + url;
            }
        }
    }
}
