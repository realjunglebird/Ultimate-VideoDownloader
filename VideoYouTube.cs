using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Media.Imaging;

namespace Ultimate_VideoDownloader
{
    public class VideoYouTube : Video
    {
        public VideoYouTube(string link)
        {
            videoLink = link;
            videoID = GetVideoID(videoLink);
            videoThumbnail = CreateVideoThumbnail(videoID);
        }
        protected override string GetVideoID(string link)
        {
            Uri videoUri = new Uri(link);
            string id = HttpUtility.ParseQueryString(videoUri.Query).Get("v");

            return id;
        }
        protected override BitmapFrame CreateVideoThumbnail(string id)
        {
            string previewUrl = $"https://img.youtube.com/vi/{id}/mqdefault.jpg";

            var img = MainWindow.webClient.DownloadData(previewUrl);
            System.IO.File.WriteAllBytes($"temp/pic{id}.jpg", img);
            Uri imgUri = new Uri(AppDomain.CurrentDomain.BaseDirectory + $"temp/pic{id}.jpg", UriKind.RelativeOrAbsolute);
            BitmapFrame thumb = BitmapFrame.Create(imgUri);
            return thumb;
        }
        public override void Download()
        {
            
        }

        public BitmapFrame GiveVideoThumbnail()
        {
            return videoThumbnail;
        }
    }
}
