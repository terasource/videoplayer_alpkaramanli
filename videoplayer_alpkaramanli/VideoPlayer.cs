using LibVLCSharp.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace videoplayer_alpkaramanli
{
    public class VideoPlayer
    {
        public LibVLC libVLC { get; set; }
        public MediaPlayer mediaPlayer { get; set; }
        public Random random { get; set; }
        public SynchronizationContext mainFormThread { get; set; }

        public List<Video> currentPlaylist { get; set; }
        public List<Video> originalPlaylist { get; set; }

        public event Action<Video> onVideoChanged;
        public int CurrentIndex { get; set; }
        public bool isPlaying { get; set; }
        public bool isLoopingVideo { get; set; }
        public bool isLoopingPlaylist { get; set; }
        public VideoPlayer(LibVLC libvlc, MediaPlayer mediaPlayer)
        {
            this.libVLC = libvlc;
            this.mediaPlayer = mediaPlayer;
            originalPlaylist = new List<Video>();
            currentPlaylist = originalPlaylist;

            mainFormThread = SynchronizationContext.Current;

            random = new Random(Environment.TickCount);

             mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Enable, 1);

             mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Color, 0xFFFFFF);

             mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Size, 100);

             mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Timeout, 2000);

             mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Position, 0); 

             mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Opacity, 255);

            mediaPlayer.EndReached += OnStopped;
        }

        public TimeSpan GetPlaylistTime()
        {
            var currentTime = TimeSpan.FromMilliseconds(mediaPlayer.Time);
            var totalTime = currentPlaylist[CurrentIndex].duration - currentTime;

            for(int i = CurrentIndex + 1; i < currentPlaylist.Count(); i++)
            {
                totalTime += currentPlaylist[i].duration;
            }

            return totalTime;
        }
        public void OnStopped(object sender, EventArgs e)
        {

            if (mainFormThread == null) NextVideoLogic();

            mainFormThread.Post(state =>
            {
                NextVideoLogic();
            }, null);

        }
        public void NextVideoLogic()
        {
            if (isLoopingVideo)
            {
                playVideoAtIndex(CurrentIndex);
            }
            else
            {
                Next();
            }
        }    
        public void UploadFile()
        { 
            OpenFileDialog videoFile = new OpenFileDialog();
            videoFile.Multiselect = true;
            videoFile.Filter = "Video Files|*.mp4;*.avi;*.mkv;*.mov;*.flv;*.wmv;*.mpeg;*.webm|All Files|*.*";

            if (videoFile.ShowDialog() == DialogResult.OK)
            {
                string[] paths = videoFile.FileNames;

                foreach (var path in paths)
                {
                    Video video = new Video(path);
                    originalPlaylist.Add(video);

                    using (var videoAttrs = TagLib.File.Create(path))
                    {
                        video.name = Path.GetFileName(path);
                        video.title = videoAttrs.Tag.Title;
                        video.duration = videoAttrs.Properties.Duration;
                        video.resolution = $"{videoAttrs.Properties.VideoWidth} x {videoAttrs.Properties.VideoHeight}";
                        video.codec = videoAttrs.Properties.Description;
                        video.bitrate = $"{videoAttrs.Properties.AudioBitrate} + {videoAttrs.Properties.PhotoQuality}";
                    }

                    var ffMpeg = new NReco.VideoConverter.FFMpegConverter();
                    using (var stream = new MemoryStream())
                    {
                        ffMpeg.GetVideoThumbnail(path, stream, 5);

                        stream.Seek(0, SeekOrigin.Begin);

                        video.thumbnail = new Bitmap(Image.FromStream(stream));
                    }
                    
                }

                CurrentIndex = 0;
                currentPlaylist = originalPlaylist;
            }
        }

        public void UploadPlaylistFromText()
        {
            OpenFileDialog textfile = new OpenFileDialog();
            textfile.Title = "Upload Playlist";
            textfile.Filter = "Json Files|*.json";
            if(textfile.ShowDialog() == DialogResult.OK)
            {
                string json = File.ReadAllText(textfile.FileName);

                currentPlaylist = JsonSerializer.Deserialize<List<Video>>(json);

                if (currentPlaylist == null) currentPlaylist = new List<Video>();
            }

            var ffMpeg = new NReco.VideoConverter.FFMpegConverter();

            for (int i = 0; i < currentPlaylist.Count(); i++)
            {
                using (var stream = new MemoryStream())
                {
                    ffMpeg.GetVideoThumbnail(currentPlaylist[i].path, stream, 5);

                    stream.Seek(0, SeekOrigin.Begin);

                    currentPlaylist[i].thumbnail = new Bitmap(Image.FromStream(stream));
                }
            }

        }

        public void SavePlaylist()
        {
            var settings = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            SaveFileDialog saveplaylist = new SaveFileDialog();
            saveplaylist.Title = "Save Playlist";
            saveplaylist.Filter = "Json Files|*.json";
            saveplaylist.DefaultExt = "json";
            if (saveplaylist.ShowDialog() == DialogResult.OK)
            {
                string json = JsonSerializer.Serialize(currentPlaylist, settings);

                File.WriteAllText(saveplaylist.FileName, json);
            }
        }
        public void DeleteFromPlayList(int index)
        {
            if(index >= 0 && index < currentPlaylist.Count)
            {
                currentPlaylist.RemoveAt(index);

                if(index < CurrentIndex)
                {
                    CurrentIndex--;
                }
            }
        }

        public void playVideoAtIndex(int index)
        {
            if (index < 0 || index >= currentPlaylist.Count()) return;

            CurrentIndex = index;
            var media = new Media(libVLC, currentPlaylist[index].path);

            mediaPlayer.Play(media);

            isPlaying = true;

            onVideoChanged?.Invoke(currentPlaylist[CurrentIndex]);
        }

        public void Stop()
        {
            mediaPlayer.Stop();
        }

        public void Pause()
        {
            mediaPlayer.Pause();
        }
        public void Next()
        {
            if (isLoopingPlaylist)
            {
                CurrentIndex = (CurrentIndex + 1) % currentPlaylist.Count();
                playVideoAtIndex(CurrentIndex);
            }
            else if (CurrentIndex < currentPlaylist.Count() - 1)
                playVideoAtIndex(++CurrentIndex);
            else
                mediaPlayer.Stop();
        }
        public void Previous()
        {
            if (isLoopingPlaylist)
            {
                CurrentIndex = (CurrentIndex + currentPlaylist.Count() - 1) % currentPlaylist.Count();
                playVideoAtIndex(CurrentIndex);
            }
            else if (CurrentIndex > 0)
                playVideoAtIndex(--CurrentIndex);
            else
                mediaPlayer.Stop();
        }


        public void playRandom()
        {
            var index = random.Next(0, currentPlaylist.Count());
            playVideoAtIndex(index);
        }

        public void SetPosition(int time) 
        {
            mediaPlayer.Position = time;
        }
    }
}
