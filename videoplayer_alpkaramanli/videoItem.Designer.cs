namespace videoplayer_alpkaramanli
{
    partial class videoItem
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            name_label = new Label();
            videoitem_tag = new Label();
            videoitem_thumbnail = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)videoitem_thumbnail).BeginInit();
            SuspendLayout();
            // 
            // name_label
            // 
            name_label.AutoSize = true;
            name_label.Location = new Point(158, 22);
            name_label.Name = "name_label";
            name_label.Size = new Size(50, 20);
            name_label.TabIndex = 0;
            name_label.Text = "label1";
            // 
            // videoitem_tag
            // 
            videoitem_tag.AutoSize = true;
            videoitem_tag.Location = new Point(13, 22);
            videoitem_tag.Name = "videoitem_tag";
            videoitem_tag.Size = new Size(17, 20);
            videoitem_tag.TabIndex = 1;
            videoitem_tag.Text = "1";
            // 
            // videoitem_thumbnail
            // 
            videoitem_thumbnail.Location = new Point(50, 3);
            videoitem_thumbnail.Name = "videoitem_thumbnail";
            videoitem_thumbnail.Size = new Size(83, 65);
            videoitem_thumbnail.SizeMode = PictureBoxSizeMode.StretchImage;
            videoitem_thumbnail.TabIndex = 2;
            videoitem_thumbnail.TabStop = false;
            // 
            // videoItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(videoitem_thumbnail);
            Controls.Add(videoitem_tag);
            Controls.Add(name_label);
            Name = "videoItem";
            Size = new Size(327, 71);
            MouseDown += videoItem_MouseDown;
            MouseMove += videoItem_MouseMove;
            MouseUp += videoItem_MouseUp;
            ((System.ComponentModel.ISupportInitialize)videoitem_thumbnail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label name_label;
        private Label videoitem_tag;
        private PictureBox videoitem_thumbnail;
    }
}
