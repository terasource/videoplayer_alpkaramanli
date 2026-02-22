namespace videoplayer_alpkaramanli
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            videoView1 = new LibVLCSharp.WinForms.VideoView();
            play_button = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            uploadToolStripMenuItem = new ToolStripMenuItem();
            loadPlaylistToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            playlist_panel = new FlowLayoutPanel();
            stop_button = new Button();
            pause_button = new Button();
            next_button = new Button();
            previous_button = new Button();
            random_button = new Button();
            panel1 = new Panel();
            loop_playlist = new CheckBox();
            loop_video = new CheckBox();
            playbackProgressBar = new ProgressBar();
            timer1 = new System.Windows.Forms.Timer(components);
            volumeBar = new TrackBar();
            label1 = new Label();
            statusStrip1 = new StatusStrip();
            playback_time = new ToolStripStatusLabel();
            time_to_end = new ToolStripStatusLabel();
            time_to_end_playlist = new ToolStripStatusLabel();
            videoInfo_button = new Button();
            ((System.ComponentModel.ISupportInitialize)videoView1).BeginInit();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)volumeBar).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // videoView1
            // 
            videoView1.BackColor = Color.Black;
            videoView1.Location = new Point(35, 31);
            videoView1.MediaPlayer = null;
            videoView1.Name = "videoView1";
            videoView1.Size = new Size(566, 332);
            videoView1.TabIndex = 0;
            videoView1.Text = "videoView1";
            // 
            // play_button
            // 
            play_button.Location = new Point(233, 12);
            play_button.Name = "play_button";
            play_button.Size = new Size(59, 29);
            play_button.TabIndex = 1;
            play_button.Text = "Play";
            play_button.UseVisualStyleBackColor = true;
            play_button.Click += play_button_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(924, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { uploadToolStripMenuItem, loadPlaylistToolStripMenuItem, toolStripMenuItem1 });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // uploadToolStripMenuItem
            // 
            uploadToolStripMenuItem.Name = "uploadToolStripMenuItem";
            uploadToolStripMenuItem.Size = new Size(211, 26);
            uploadToolStripMenuItem.Text = "Upload VIdeo File";
            uploadToolStripMenuItem.Click += uploadToolStripMenuItem_Click;
            // 
            // loadPlaylistToolStripMenuItem
            // 
            loadPlaylistToolStripMenuItem.Name = "loadPlaylistToolStripMenuItem";
            loadPlaylistToolStripMenuItem.Size = new Size(211, 26);
            loadPlaylistToolStripMenuItem.Text = "Load Playlist";
            loadPlaylistToolStripMenuItem.Click += loadPlaylistToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(211, 26);
            toolStripMenuItem1.Text = "Save";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // playlist_panel
            // 
            playlist_panel.Location = new Point(625, 43);
            playlist_panel.Name = "playlist_panel";
            playlist_panel.Size = new Size(266, 332);
            playlist_panel.TabIndex = 3;
            // 
            // stop_button
            // 
            stop_button.Location = new Point(153, 44);
            stop_button.Name = "stop_button";
            stop_button.Size = new Size(74, 29);
            stop_button.TabIndex = 4;
            stop_button.Text = "Stop";
            stop_button.UseVisualStyleBackColor = true;
            stop_button.Click += stop_button_Click;
            // 
            // pause_button
            // 
            pause_button.Location = new Point(233, 44);
            pause_button.Name = "pause_button";
            pause_button.Size = new Size(59, 29);
            pause_button.TabIndex = 5;
            pause_button.Text = "Pause";
            pause_button.UseVisualStyleBackColor = true;
            pause_button.Click += pause_button_Click;
            // 
            // next_button
            // 
            next_button.Location = new Point(298, 12);
            next_button.Name = "next_button";
            next_button.Size = new Size(74, 29);
            next_button.TabIndex = 8;
            next_button.Text = "Next";
            next_button.UseVisualStyleBackColor = true;
            next_button.Click += next_button_Click;
            // 
            // previous_button
            // 
            previous_button.Location = new Point(153, 12);
            previous_button.Name = "previous_button";
            previous_button.Size = new Size(74, 29);
            previous_button.TabIndex = 9;
            previous_button.Text = "Previous";
            previous_button.UseVisualStyleBackColor = true;
            previous_button.Click += previous_button_Click;
            // 
            // random_button
            // 
            random_button.Location = new Point(298, 44);
            random_button.Name = "random_button";
            random_button.Size = new Size(74, 29);
            random_button.TabIndex = 10;
            random_button.Text = "Random";
            random_button.UseVisualStyleBackColor = true;
            random_button.Click += random_button_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(loop_playlist);
            panel1.Controls.Add(loop_video);
            panel1.Controls.Add(previous_button);
            panel1.Controls.Add(random_button);
            panel1.Controls.Add(play_button);
            panel1.Controls.Add(stop_button);
            panel1.Controls.Add(next_button);
            panel1.Controls.Add(pause_button);
            panel1.Location = new Point(35, 404);
            panel1.Name = "panel1";
            panel1.Size = new Size(388, 87);
            panel1.TabIndex = 11;
            // 
            // loop_playlist
            // 
            loop_playlist.AutoSize = true;
            loop_playlist.Location = new Point(18, 49);
            loop_playlist.Name = "loop_playlist";
            loop_playlist.Size = new Size(115, 24);
            loop_playlist.TabIndex = 12;
            loop_playlist.Text = "Loop Playlist";
            loop_playlist.UseVisualStyleBackColor = true;
            // 
            // loop_video
            // 
            loop_video.AutoSize = true;
            loop_video.Location = new Point(18, 15);
            loop_video.Name = "loop_video";
            loop_video.Size = new Size(108, 24);
            loop_video.TabIndex = 11;
            loop_video.Text = "Loop Video";
            loop_video.UseVisualStyleBackColor = true;
            // 
            // playbackProgressBar
            // 
            playbackProgressBar.Location = new Point(35, 369);
            playbackProgressBar.Name = "playbackProgressBar";
            playbackProgressBar.Size = new Size(566, 29);
            playbackProgressBar.TabIndex = 13;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // volumeBar
            // 
            volumeBar.Location = new Point(448, 434);
            volumeBar.Maximum = 100;
            volumeBar.Name = "volumeBar";
            volumeBar.Size = new Size(130, 56);
            volumeBar.TabIndex = 14;
            volumeBar.TickFrequency = 10;
            volumeBar.Scroll += volumeBar_Scroll;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(478, 404);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 15;
            label1.Text = "Volume";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { playback_time, time_to_end, time_to_end_playlist });
            statusStrip1.Location = new Point(0, 505);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(924, 26);
            statusStrip1.TabIndex = 17;
            statusStrip1.Text = "statusStrip1";
            statusStrip1.ItemClicked += statusStrip1_ItemClicked;
            // 
            // playback_time
            // 
            playback_time.Name = "playback_time";
            playback_time.Size = new Size(104, 20);
            playback_time.Text = "Playback Time";
            // 
            // time_to_end
            // 
            time_to_end.Name = "time_to_end";
            time_to_end.Size = new Size(89, 20);
            time_to_end.Text = "Time to end";
            // 
            // time_to_end_playlist
            // 
            time_to_end_playlist.Name = "time_to_end_playlist";
            time_to_end_playlist.Size = new Size(140, 20);
            time_to_end_playlist.Text = "Time to end playlist";
            // 
            // videoInfo_button
            // 
            videoInfo_button.Location = new Point(706, 381);
            videoInfo_button.Name = "videoInfo_button";
            videoInfo_button.Size = new Size(94, 29);
            videoInfo_button.TabIndex = 18;
            videoInfo_button.Text = "Info";
            videoInfo_button.UseVisualStyleBackColor = true;
            videoInfo_button.Click += videoInfo_button_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 531);
            Controls.Add(videoInfo_button);
            Controls.Add(statusStrip1);
            Controls.Add(label1);
            Controls.Add(volumeBar);
            Controls.Add(playbackProgressBar);
            Controls.Add(panel1);
            Controls.Add(playlist_panel);
            Controls.Add(videoView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)videoView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)volumeBar).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LibVLCSharp.WinForms.VideoView videoView1;
        private Button play_button;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem uploadToolStripMenuItem;
        private FlowLayoutPanel playlist_panel;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem loadPlaylistToolStripMenuItem;
        private Button stop_button;
        private Button pause_button;
        private Button next_button;
        private Button previous_button;
        private Button random_button;
        private Panel panel1;
        private CheckBox loop_playlist;
        private CheckBox loop_video;
        private ProgressBar playbackProgressBar;
        private System.Windows.Forms.Timer timer1;
        private TrackBar volumeBar;
        private Label label1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel playback_time;
        private ToolStripStatusLabel time_to_end;
        private ToolStripStatusLabel time_to_end_playlist;
        private Button videoInfo_button;
    }
}
