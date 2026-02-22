using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace videoplayer_alpkaramanli
{
    public partial class videoItem : UserControl
    {
        private Control activeControl;
        private FlowLayoutPanel panel;

        public Video video;
        public videoItem()
        {
            InitializeComponent();

            connectEvents(this);

            this.BackColor = Color.Azure;
        }

        public void connectEvents(Control parent)
        {

            foreach (Control c in parent.Controls)
            {
                c.Click += (sender, e) => this.OnClick(e);
                c.MouseDown += videoItem_MouseDown;
                c.MouseUp += videoItem_MouseUp;

                c.MouseMove += videoItem_MouseMove;

                if (c.HasChildren)
                {
                    connectEvents(c);
                }
            }
        }

        public void SetData(Video video)
        {
            this.video = video;
            name_label.Text = video.name;
            videoitem_tag.Text = ((int)this.Tag + 1).ToString();
            videoitem_thumbnail.Image = video.thumbnail;
        }


        private Point mousedownpos;
        public bool isDragging;
        public event Action<int> onDeleteRequest;
        private void videoItem_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                onDeleteRequest?.Invoke((int)this.Tag);
            }

            if(e.Button == MouseButtons.Left)
            {
                mousedownpos = e.Location;
                isDragging = false;

                Control clickedControl = sender as Control;

                while(clickedControl != null && !(clickedControl.Parent is FlowLayoutPanel))
                {
                    clickedControl = clickedControl.Parent;
                }

                activeControl = clickedControl;
            }
        }

        private void videoItem_MouseMove(object sender, MouseEventArgs e)
        {
            if (activeControl == null) return;

            if(Math.Abs(e.X - mousedownpos.X) > 5 || Math.Abs(e.Y - mousedownpos.Y) > 5)
                isDragging = true;

            if (isDragging)
            {
                panel = activeControl.Parent as FlowLayoutPanel;

                Point mousePos = panel.PointToClient(Control.MousePosition);
                Control target = panel.GetChildAtPoint(mousePos);

                if(target != null && target != activeControl)
                {
                    Control foundcontrol = target;

                    int index = panel.Controls.GetChildIndex(foundcontrol);

                    if (index != -1)
                        panel.Controls.SetChildIndex(activeControl, index);

                    panel.Invalidate();
                }

            }
        }

        private void videoItem_MouseUp(object sender, MouseEventArgs e)
        {
            if (activeControl == null || panel == null) return;

            List<Video> newVideoPlaylist = new List<Video>();

            for(int i = 0; i < panel.Controls.Count; i++)
            {
                if (panel.Controls[i] is videoItem videoItem)
                {
                    videoItem.Tag = i;
                    videoItem.videoitem_tag.Text = (i + 1).ToString();
                    newVideoPlaylist.Add(videoItem.video);
                }

            }

            var mainform = this.FindForm() as Form1;

            if (mainform == null) return;

            mainform.videoPlayer.currentPlaylist.Clear();
            mainform.videoPlayer.currentPlaylist.AddRange(newVideoPlaylist);


            Video currentVideo = mainform.videoPlayer.currentPlaylist[mainform.videoPlayer.CurrentIndex];
            int newIndex = mainform.videoPlayer.currentPlaylist.IndexOf(currentVideo);

            mainform.videoPlayer.CurrentIndex = newIndex;

            activeControl = null;

        }
    }
}
