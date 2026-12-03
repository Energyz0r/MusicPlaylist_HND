using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MusicPlaylist_HND
{
    public partial class NewSongForms : Form
    {
        public Playlist playlist;
        public NewSongForms()
        {
            InitializeComponent();
        }

        private void btnAddNewSong_Click(object sender, EventArgs e)
        {
            if (!playlist.CanHold(playlist.Songs.Count + 1))
            {
                MessageBox.Show("This free playlist is full (limit " + playlist.Capacity + " songs)");
                return;
            }
            //get song details from text boxes
            string author = txtBoxSongAuthor.Text;
            string name = txtBoxSongName.Text;
            int duration;
            if (!int.TryParse(txtBoxSongDuration.Text, out duration))
            {
                MessageBox.Show("Please enter a valid duration in seconds.");
                return;
            }

            Song song = new Song(name, author, duration);
            Program.songData[name] = song;
            //add the song to the playlist hashset
            playlist.Songs.Add(name);

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
