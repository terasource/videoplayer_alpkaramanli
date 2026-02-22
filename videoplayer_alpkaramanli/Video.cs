using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace videoplayer_alpkaramanli
{
    public class Video
    {
        //base
        public string path { get; set; }
        public string name { get; set; }

        //metadatas
        public string title { get; set; }
        public TimeSpan duration { get; set; }
        public string resolution { get; set; }
        public string codec { get; set; }
        public string bitrate { get; set; }

        [JsonIgnore]
        public Image thumbnail { get; set; }

        public Video(string path)
        {
            this.path = path;
        }
        public Video() { }
    }
}
