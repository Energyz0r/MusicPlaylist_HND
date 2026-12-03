namespace MusicPlaylist_HND
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpBoxPlayLists = new System.Windows.Forms.GroupBox();
            this.lblAvailablePlaylists = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnNewPlaylist = new System.Windows.Forms.Button();
            this.lstBoxPlaylist = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnRemoveSong = new System.Windows.Forms.Button();
            this.btnAddSong = new System.Windows.Forms.Button();
            this.lblTotalLength = new System.Windows.Forms.Label();
            this.lblSongs = new System.Windows.Forms.Label();
            this.lstViewSongs = new System.Windows.Forms.ListView();
            this.Author = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Duration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnCombinePlaylists = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnExit = new System.Windows.Forms.Button();
            this.grpBoxPlayLists.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBoxPlayLists
            // 
            this.grpBoxPlayLists.Controls.Add(this.lblAvailablePlaylists);
            this.grpBoxPlayLists.Controls.Add(this.btnDelete);
            this.grpBoxPlayLists.Controls.Add(this.btnNewPlaylist);
            this.grpBoxPlayLists.Controls.Add(this.lstBoxPlaylist);
            this.grpBoxPlayLists.Location = new System.Drawing.Point(11, 12);
            this.grpBoxPlayLists.Name = "grpBoxPlayLists";
            this.grpBoxPlayLists.Size = new System.Drawing.Size(201, 368);
            this.grpBoxPlayLists.TabIndex = 0;
            this.grpBoxPlayLists.TabStop = false;
            this.grpBoxPlayLists.Text = "PlayLists";
            // 
            // lblAvailablePlaylists
            // 
            this.lblAvailablePlaylists.AutoSize = true;
            this.lblAvailablePlaylists.Location = new System.Drawing.Point(6, 340);
            this.lblAvailablePlaylists.Name = "lblAvailablePlaylists";
            this.lblAvailablePlaylists.Size = new System.Drawing.Size(96, 13);
            this.lblAvailablePlaylists.TabIndex = 3;
            this.lblAvailablePlaylists.Text = "Available Playlists: ";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(103, 297);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(92, 23);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnNewPlaylist
            // 
            this.btnNewPlaylist.Location = new System.Drawing.Point(7, 297);
            this.btnNewPlaylist.Name = "btnNewPlaylist";
            this.btnNewPlaylist.Size = new System.Drawing.Size(89, 23);
            this.btnNewPlaylist.TabIndex = 1;
            this.btnNewPlaylist.Text = "New Playlist";
            this.btnNewPlaylist.UseVisualStyleBackColor = true;
            this.btnNewPlaylist.Click += new System.EventHandler(this.btnNewPlaylist_Click);
            // 
            // lstBoxPlaylist
            // 
            this.lstBoxPlaylist.FormattingEnabled = true;
            this.lstBoxPlaylist.Location = new System.Drawing.Point(7, 20);
            this.lstBoxPlaylist.Name = "lstBoxPlaylist";
            this.lstBoxPlaylist.Size = new System.Drawing.Size(187, 251);
            this.lstBoxPlaylist.TabIndex = 0;
            this.lstBoxPlaylist.SelectedIndexChanged += new System.EventHandler(this.lstBoxPlaylist_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnRemoveSong);
            this.groupBox1.Controls.Add(this.btnAddSong);
            this.groupBox1.Controls.Add(this.lblTotalLength);
            this.groupBox1.Controls.Add(this.lblSongs);
            this.groupBox1.Controls.Add(this.lstViewSongs);
            this.groupBox1.Location = new System.Drawing.Point(231, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(542, 368);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Songs";
            // 
            // btnRemoveSong
            // 
            this.btnRemoveSong.Location = new System.Drawing.Point(91, 297);
            this.btnRemoveSong.Name = "btnRemoveSong";
            this.btnRemoveSong.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveSong.TabIndex = 4;
            this.btnRemoveSong.Text = "Remove Song";
            this.btnRemoveSong.UseVisualStyleBackColor = true;
            this.btnRemoveSong.Click += new System.EventHandler(this.btnRemoveSong_Click);
            // 
            // btnAddSong
            // 
            this.btnAddSong.Location = new System.Drawing.Point(10, 297);
            this.btnAddSong.Name = "btnAddSong";
            this.btnAddSong.Size = new System.Drawing.Size(75, 23);
            this.btnAddSong.TabIndex = 3;
            this.btnAddSong.Text = "Add Song";
            this.btnAddSong.UseVisualStyleBackColor = true;
            this.btnAddSong.Click += new System.EventHandler(this.btnAddSong_Click);
            // 
            // lblTotalLength
            // 
            this.lblTotalLength.AutoSize = true;
            this.lblTotalLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalLength.Location = new System.Drawing.Point(388, 340);
            this.lblTotalLength.Name = "lblTotalLength";
            this.lblTotalLength.Size = new System.Drawing.Size(87, 13);
            this.lblTotalLength.TabIndex = 2;
            this.lblTotalLength.Text = "Total Length: ";
            // 
            // lblSongs
            // 
            this.lblSongs.AutoSize = true;
            this.lblSongs.Location = new System.Drawing.Point(7, 339);
            this.lblSongs.Name = "lblSongs";
            this.lblSongs.Size = new System.Drawing.Size(43, 13);
            this.lblSongs.TabIndex = 1;
            this.lblSongs.Text = "Songs: ";
            // 
            // lstViewSongs
            // 
            this.lstViewSongs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Author,
            this.colName,
            this.Duration});
            this.lstViewSongs.HideSelection = false;
            this.lstViewSongs.Location = new System.Drawing.Point(7, 20);
            this.lstViewSongs.Name = "lstViewSongs";
            this.lstViewSongs.Size = new System.Drawing.Size(529, 251);
            this.lstViewSongs.TabIndex = 0;
            this.lstViewSongs.UseCompatibleStateImageBehavior = false;
            this.lstViewSongs.View = System.Windows.Forms.View.Details;
            // 
            // Author
            // 
            this.Author.Text = "Author";
            this.Author.Width = 150;
            // 
            // colName
            // 
            this.colName.Text = "Name";
            this.colName.Width = 295;
            // 
            // Duration
            // 
            this.Duration.Text = "Duration";
            this.Duration.Width = 80;
            // 
            // btnCombinePlaylists
            // 
            this.btnCombinePlaylists.Location = new System.Drawing.Point(11, 397);
            this.btnCombinePlaylists.Name = "btnCombinePlaylists";
            this.btnCombinePlaylists.Size = new System.Drawing.Size(194, 23);
            this.btnCombinePlaylists.TabIndex = 2;
            this.btnCombinePlaylists.Text = "Combine Playlists...";
            this.btnCombinePlaylists.UseVisualStyleBackColor = true;
            this.btnCombinePlaylists.Click += new System.EventHandler(this.btnCombinePlaylists_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(692, 397);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnCombinePlaylists);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpBoxPlayLists);
            this.Name = "Form1";
            this.Text = "Music Playlist";
            this.grpBoxPlayLists.ResumeLayout(false);
            this.grpBoxPlayLists.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBoxPlayLists;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNewPlaylist;
        private System.Windows.Forms.ListBox lstBoxPlaylist;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListView lstViewSongs;
        private System.Windows.Forms.Label lblAvailablePlaylists;
        private System.Windows.Forms.ColumnHeader Author;
        private System.Windows.Forms.ColumnHeader colName;
        public System.Windows.Forms.ColumnHeader Duration;
        private System.Windows.Forms.Button btnAddSong;
        private System.Windows.Forms.Label lblTotalLength;
        private System.Windows.Forms.Label lblSongs;
        private System.Windows.Forms.Button btnRemoveSong;
        private System.Windows.Forms.Button btnCombinePlaylists;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnExit;
    }
}

