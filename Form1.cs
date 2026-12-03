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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void btnNewPlaylist_Click(object sender, EventArgs e)
        {
            NewPlaylistForm newForm = new NewPlaylistForm();
            newForm.ShowDialog();
            ShowPlaylists();
        }

        public void ShowPlaylists()
        {
            //clear listbox
            lstBoxPlaylist.Items.Clear();
            //loop through all playlists and add to listbox
            for (int i = 0; i < Program.playlistCount; i++)
            {
                lstBoxPlaylist.Items.Add(Program.playlists[i].Name);
            }

            lblAvailablePlaylists.Text = "Available Playlists: " + Program.playlistCount;
        }

        private void btnAddSong_Click(object sender, EventArgs e)
        {
            //check if a playlist is selected
            if (lstBoxPlaylist.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a playlist to add a song to.");
                return;
            }

            NewSongForms songForm = new NewSongForms();
            //pass the selected playlist to the new song form
            songForm.playlist = Program.playlists[lstBoxPlaylist.SelectedIndex];

            //open the new song form
            songForm.ShowDialog();

            ShowSongs();

        }

        //method to show songs in the selected playlist
        private void ShowSongs()
        {
            //clear listbox
            lstViewSongs.Items.Clear();

            //stop if no playlist is selected
            if (lstBoxPlaylist.SelectedIndex == -1)
            {
                return;
            }
            //get the selected playlist
            Playlist selectedPlaylist = Program.playlists[lstBoxPlaylist.SelectedIndex];

            int total = 0;

            foreach (string songName in selectedPlaylist.Songs)
            {
                Song song = Program.songData[songName];

                ListViewItem item = new ListViewItem(song.Author);
                item.SubItems.Add(song.Name);
                item.SubItems.Add(song.Duration.ToString());
                lstViewSongs.Items.Add(item);

                total = total + song.Duration;
            }
            //show how many songs and the total length in minutes and seconds
            ShowTotals(selectedPlaylist.Songs.Count, total);
        }

        private void ShowTotals(int songCount, int totalSeconds)
        {
            lblSongs.Text = "Songs: " + songCount;
            lblTotalLength.Text = "Total Length: " + (totalSeconds / 60) + "m " + (totalSeconds % 60) + "s";
        }

        // lstbox selected index changed event to show songs in the selected playlist

        private void lstBoxPlaylist_SelectedIndexChanged(object sender, EventArgs e)
        {

            ShowSongs();
        }

        private void btnCombinePlaylists_Click(object sender, EventArgs e)
        {
            //link to combine form
            CombineForm combineForm = new CombineForm();

            //open it and wait for it to close
            combineForm.ShowDialog();

            //show the updated playlists
            ShowPlaylists();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //stop if no playlist is selected
            if (lstBoxPlaylist.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a playlist to delete.");
                return;
            }

            //position of the playlist to delete
            int index = lstBoxPlaylist.SelectedIndex;

            //move every playlist after the deleted one up one position in the array
            for (int i = index; i < Program.playlistCount - 1; i++)
            {
                Program.playlists[i] = Program.playlists[i + 1];
            }
            //ask before deleting
            if (MessageBox.Show("Delete this playlist?", "Delete", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            //the last playlist is now empty so set it to null
            Program.playlists[Program.playlistCount - 1] = null;

            //count playlists down by 1
            Program.playlistCount--;

            //show list and clear songs
            ShowPlaylists();
            ShowSongs();
            ShowTotals(0, 0);

        }

        private void btnRemoveSong_Click(object sender, EventArgs e)
        {
            //check if a playlist is selected
            if (lstBoxPlaylist.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a playlist first.");
                return;
            }

            //check if a song is selected
            if (lstViewSongs.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a song to remove.");
                return;
            }

            //get selected playlist
            Playlist selectedPlaylist = Program.playlists[lstBoxPlaylist.SelectedIndex];

            //get selected song
            string songName = lstViewSongs.SelectedItems[0].SubItems[1].Text;

            //take the song out of the playlist hashset
            selectedPlaylist.Songs.Remove(songName);

            //update the song list
            ShowSongs();
        }
    }
}
