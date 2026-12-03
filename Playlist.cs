using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlaylist_HND
{
    public class Playlist
    {
        public string Name;

        public bool isPremium;

        public HashSet<string> Songs;

        public Playlist(string name, bool isPremium)
        {
            this.Name = name;
            this.isPremium = isPremium;
            //emptry hashset to hold songs in playlist
            Songs = new HashSet<string>();
        }

        //free playlists can only have 100 songs
        public int Capacity = 100;

        //true when the playlist has room for this many songs
        public bool CanHold(int songCount)
        {
            //premium playlists have no limit
            if (isPremium)
            {
                return true;
            }
            return songCount <= Capacity;
        }
    }
}
