using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;


namespace videoplayer_alpkaramanli
{
    public partial class Form1 : Form
    {
        public VideoPlayer videoPlayer;

        public LibVLC libVLC;
        public MediaPlayer mediaPlayer;
        public Form1()
        {
            InitializeComponent();

            Core.Initialize();

            libVLC = new LibVLC();
            mediaPlayer = new MediaPlayer(libVLC);

            videoPlayer = new VideoPlayer(libVLC, mediaPlayer);

            videoView1.MediaPlayer = videoPlayer.mediaPlayer;

            playbackProgressBar.MouseDown += playbackProgressBar_MouseDown;
            videoPlayer.onVideoChanged += OnVideoChanged;
        }

        public void OnVideoChanged(Video video)
        {
            this.Invoke(new Action(() =>
            {
                playbackProgressBar.Minimum = 0;
                playbackProgressBar.Maximum = (int)video.duration.TotalMilliseconds;
                playbackProgressBar.Value = 0;

                timer1.Start();
            }));
        }

        private void PopulatePlayList()
        {
            playlist_panel.Controls.Clear();

            for (int i = 0; i < videoPlayer.currentPlaylist.Count(); i++)
            {
                var video = videoPlayer.currentPlaylist[i];
                var item = new videoItem();
                item.Tag = i;
                item.SetData(video);

                item.Click += (s, e) =>
                {
                    videoItem video = s as videoItem;
                    if (video != null && !video.isDragging)
                    {
                        int index = (int)video.Tag;

                        videoPlayer.CurrentIndex = index;

                        videoPlayer.playVideoAtIndex(index);

                        playbackProgressBar.Minimum = 0;
                        playbackProgressBar.Value = 0;
                        playbackProgressBar.Maximum = (int)video.video.duration.TotalMilliseconds;

                        timer1.Start();
                    }
                };

                item.onDeleteRequest += (index) =>
                {
                    videoPlayer.DeleteFromPlayList(index);

                    PopulatePlayList();
                };

                playlist_panel.Controls.Add(item);
            }
        }

        private void play_button_Click(object sender, EventArgs e)
        {
            videoPlayer.playVideoAtIndex(videoPlayer.CurrentIndex);
            timer1.Start();
        }


        private void uploadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            videoPlayer.UploadFile();
            PopulatePlayList();
        }
        private void loadPlaylistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            videoPlayer.UploadPlaylistFromText();
            PopulatePlayList();
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            videoPlayer.SavePlaylist();
        }

        private void stop_button_Click(object sender, EventArgs e)
        {
            videoPlayer.Stop();
            timer1.Stop();
            playbackProgressBar.Value = 0;
        }

        private void pause_button_Click(object sender, EventArgs e)
        {
            videoPlayer.Pause();
            timer1.Stop();
        }

        private void loop_video_CheckStateChanged(object sender, EventArgs e)
        {
            videoPlayer.isLoopingVideo = loop_video.Checked;
        }

        private void loop_playlist_CheckStateChanged(object sender, EventArgs e)
        {
            videoPlayer.isLoopingPlaylist = loop_playlist.Checked;
        }

        private void next_button_Click(object sender, EventArgs e)
        {
            videoPlayer.Next();
        }

        private void previous_button_Click(object sender, EventArgs e)
        {
            videoPlayer.Previous();
        }

        private void random_button_Click(object sender, EventArgs e)
        {
            videoPlayer.playRandom();
        }

        private void playbackProgressBar_MouseDown(object sender, MouseEventArgs e)
        {
            float ratio = (float)e.X / playbackProgressBar.Width;
            int target = (int)(ratio * playbackProgressBar.Maximum);

            videoPlayer.mediaPlayer.Position = ratio;

            if (target < playbackProgressBar.Maximum)
            {
                playbackProgressBar.Value = target + 1;
                playbackProgressBar.Value = target;
            }
            else
            {
                playbackProgressBar.Value = target;
            }

            var totalTime = TimeSpan.FromMilliseconds(videoPlayer.mediaPlayer.Length);
            string time_format = (totalTime.TotalHours >= 1) ? @"hh\:mm\:ss" : @"mm\:ss";

            var time = TimeSpan.FromMilliseconds(videoPlayer.mediaPlayer.Time);
            string formattedTime = time.ToString(time_format);

            videoPlayer.mediaPlayer.SetMarqueeString(VideoMarqueeOption.Text, formattedTime);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            var time = (int)mediaPlayer.Time;
            if (time == -1)
            {
                playbackProgressBar.Value = 0;
                return;
            }
            playbackProgressBar.Value = time;


            var currentTime = TimeSpan.FromMilliseconds(mediaPlayer.Time);
            playback_time.Text = currentTime.ToString(@"hh\:mm\:ss");
            var remainingTime = videoPlayer.currentPlaylist[videoPlayer.CurrentIndex].duration - currentTime;
            time_to_end.Text = remainingTime.ToString(@"hh\:mm\:ss");

            time_to_end_playlist.Text = videoPlayer.GetPlaylistTime().ToString(@"hh\:mm\:ss");
        }

        private void volumeBar_Scroll(object sender, EventArgs e)
        {
            mediaPlayer.Volume = volumeBar.Value;
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void videoInfo_button_Click(object sender, EventArgs e)
        {
            if (videoPlayer.CurrentIndex == -1 || videoPlayer.currentPlaylist.Count == 0) return;

            var currentVideo = videoPlayer.currentPlaylist[videoPlayer.CurrentIndex];

            string information = "Video Informations \n";
            information += $"Name: {currentVideo.name} \n";
            information += $"Path:{currentVideo.path} \n";
            information += $"Title: {currentVideo.title} \n";
            information += $"Duration: {currentVideo.duration:hh\\:mm\\:ss} \n";
            information += $"Resolution: {currentVideo.resolution} \n";
            information += $"Codec: {currentVideo.codec} \n";
            information += $"Bitrate: {currentVideo.bitrate} \n";

            MessageBox.Show(information, "Video Informations", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
