using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace Ultimate_VideoDownloader
{
    public abstract class Video
    {
        protected string videoLink;
        protected string videoID;
        protected BitmapFrame videoThumbnail;
        protected string videoTitle;

        protected abstract string GetVideoID(string link);
        protected abstract BitmapFrame CreateVideoThumbnail(string id);
        public abstract void Download();

        public BitmapFrame GetVideoThumbnail()
        {
            return videoThumbnail;
        }

    }
}
