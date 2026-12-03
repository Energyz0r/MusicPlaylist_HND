using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace MusicPlaylist_HND
{
    public partial class CombineForm : Form
    {
        public CombineForm()
        {
            InitializeComponent();
        }

        //keeps the last result so the save button can use it
        private HashSet<string> lastResult;



        private void btnShowResult_Click(object sender, EventArgs e)
        {
            //make sure both playlists are selected
            if (cmbBoxPlaylistA.SelectedIndex == -1 || cmbBoxPlaylistB.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both playlists!");
                return;
            }

            //get the two playlists that were picked
            Playlist playlistA = Program.playlists[cmbBoxPlaylistA.SelectedIndex];
            Playlist playlistB = Program.playlists[cmbBoxPlaylistB.SelectedIndex];

            //create a hashset to hold the results of the operation
            HashSet<string> result;


            //Check the Radiobuttons to see which operation to perform
            if (btnUnion.Checked)
            {
                result = DoUnion(playlistA, playlistB);
            }
            else if (btnIntersect.Checked)
            {
                result = DoIntersect(playlistA, playlistB);
            }
            else if (btnExcept.Checked)
            {
                result = DoExcept(playlistA, playlistB);
            }
            else if (btnClear.Checked)
            {
                result = DoClear(playlistA);
            }
            else
            {
                MessageBox.Show("Please pick an operation!");
                return;
            }



            ShowResult(result);

            SaveLastResult(result);

        }

        //remembers the result so it can be saved as a playlist later
        private void SaveLastResult(HashSet<string> result)
        {
            lastResult = result;
        }

        private HashSet<string> DoUnion(Playlist a, Playlist b)
        {
            //copy a so the real playlist is not changed
            HashSet<string> result = new HashSet<string>(a.Songs);
            result.UnionWith(b.Songs);
            return result;
        }

        //only the songs that are in both a and b
        private HashSet<string> DoIntersect(Playlist a, Playlist b)
        {
            HashSet<string> result = new HashSet<string>(a.Songs);
            result.IntersectWith(b.Songs);
            return result;
        }

        //songs in a that are not in b
        private HashSet<string> DoExcept(Playlist a, Playlist b)
        {
            HashSet<string> result = new HashSet<string>(a.Songs);
            result.ExceptWith(b.Songs);
            return result;
        }

        //empties the result
        private HashSet<string> DoClear(Playlist a)
        {
            HashSet<string> result = new HashSet<string>(a.Songs);
            result.Clear();
            return result;
        }



        //ticks the compare boxes

        //show songs from reults in the listbox
        private void ShowResult(HashSet<string> songs)
        {
            //clear listbox
            lstBoxResult.Items.Clear();

            int total = 0;

            foreach (Song song in SortSongs(songs))
            {
                ListViewItem item = new ListViewItem(song.Author);
                item.SubItems.Add(song.Name);
                item.SubItems.Add(song.Duration.ToString());
                lstBoxResult.Items.Add(item);

                total = total + song.Duration;
            }

            ShowTotals(songs.Count, total);
        }//end of ShowResult

        private void ShowTotals(int songCount, int totalSeconds)
        {
            lblSongs.Text = "Songs: " + songCount;
            lblTotalLength.Text = "Total Length: " + (totalSeconds / 60) + "m " + (totalSeconds % 60) + "s";
        }
        private void LoadPlaylists(object sender, EventArgs e)
        {
            //populate the comboboxes with the names of the playlists
            for (int i = 0; i < Program.playlistCount; i++)
            {
                cmbBoxPlaylistA.Items.Add(Program.playlists[i].Name);
                cmbBoxPlaylistB.Items.Add(Program.playlists[i].Name);
            }
        }//end of LoadPlaylists

        //saves the last result as a new playlist
        private void SaveAsPlaylist(bool isPremium)
        {
            //stop if show result was not pressed yet
            if (lastResult == null)
            {
                MessageBox.Show("Press Show Result first!");
                return;
            }

            string name = txtBoxNewName.Text;

            //create a new playlist, premium or free
            Playlist newPlaylist = new Playlist(name, isPremium);

            //stop if the result has too many songs for a free playlist
            if (!newPlaylist.CanHold(lastResult.Count))
            {
                MessageBox.Show("Too many songs for a free playlist (limit " + newPlaylist.Capacity + " songs)");
                return;
            }

            //copy the result songs into the new playlist
            newPlaylist.Songs = new HashSet<string>(lastResult);

            Program.playlists[Program.playlistCount] = newPlaylist;
            Program.playlistCount++;
            cmbBoxPlaylistA.Items.Add(name);
            cmbBoxPlaylistB.Items.Add(name);

            if (isPremium)
            {
                MessageBox.Show("Saved premium playlist " + name);
            }
            else
            {
                MessageBox.Show("Saved free playlist " + name + " (limit " + newPlaylist.Capacity + " songs)");
            }
        }

        private void btnSavePlaylist_Click(object sender, EventArgs e)
        {
            SaveAsPlaylist(false);
        }

        private void btnSavePremiumPlaylist_Click(object sender, EventArgs e)
        {
            SaveAsPlaylist(true);

        }

        //puts the result songs in an array and sorts it
        private Song[] SortSongs(HashSet<string> songs)
        {
            //copy the songs into an array
            Song[] list = new Song[songs.Count];
            int i = 0;
            foreach (string songName in songs)
            {
                list[i] = Program.songData[songName];
                i++;
            }

            if (rdoSortAuthor.Checked)
            {
                //make an array of authors to sort by
                string[] authors = new string[list.Length];
                for (int j = 0; j < list.Length; j++)
                {
                    authors[j] = list[j].Author;
                }
                //sorts the songs by author
                Array.Sort(authors, list);
            }
            else if (rdoSortName.Checked)
            {
                //make an array of song names to sort by
                string[] names = new string[list.Length];
                for (int j = 0; j < list.Length; j++)
                {
                    names[j] = list[j].Name;
                }
                //sorts the songs by name
                Array.Sort(names, list);
            }
            else if (rdoSortDuration.Checked)
            {
                //make an array of durations to sort by
                int[] durations = new int[list.Length];
                for (int j = 0; j < list.Length; j++)
                {
                    durations[j] = list[j].Duration;
                }
                //sorts the songs by duration
                Array.Sort(durations, list);
            }
            else if (rdoSortDescending.Checked)
            {
                //sorts the songs by duration in descending order
                Array.Sort(list, (x, y) => y.Duration.CompareTo(x.Duration));
            }

            return list;
        }

    }
}
