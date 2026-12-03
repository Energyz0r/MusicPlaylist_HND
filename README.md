# Music Playlist HND

A Windows Forms app in C# to make playlists, add songs and combine playlists using HashSets.

**   What it does**

- New Playlist (free or premium)
- free playlists can have up to 100 songs, premium has no limit
- Add Song with author, name and duration in seconds
- Remove Song
- Delete playlist
- shows how many songs and the total length
-  Combine  Playlists with Union, Intersect, Except and Clear
- sort the result by author, name or duration
- Save or Save Premium the result as a new playlist

**   HashSet methods used**

- Add - add a song
- Remove - remove a song
- Count - number of songs
- UnionWith - all songs from A and B
- IntersectWith - songs in both
- ExceptWith - songs in A but not in B
- Clear - empty result

**   Files**

- Program.cs - holds the playlists array and the song data
- Playlist.cs - playlist name, premium, songs hashset and the song limit
- Song.cs - song name, author and duration
- Form1.cs - main window
- NewPlaylistForm.cs - window to make a playlist
- NewSongForms.cs - window to add a song
- CombineForm.cs - window to combine, sort and save playlists

**   How to run**

1. open MusicPlaylist_HND.slnx in Visual Studio
2. press F5
3. make a playlist, click it and add songs
4. make another playlist and press Combine Playlists

The playlists are lost when the app is closed.

**   Steps**

1. made a picture of each window first
2. made the main window with a listbox for playlists and a listview for songs
3. fixed designer errors (a column called Name, and a group that showed "Default")
4. put the playlists and songs in Program.cs so all windows can use them
5. made the Playlist and Song classes, the playlist has a hashset for the songs
6. New Playlist window, ShowDialog so the list updates after it closes
7. Add Song window with a check that the duration is a number
8. ShowSongs to fill the listview when a playlist is clicked
9. Remove Song and Delete playlist
10. Combine window with a separate method for each operation
11. Save and Save Premium buttons using one method
12. 100 song limit for free playlists with CanHold
13. changed the compare boxes to sorting, a hashset has no order so the songs go in an array and use Array.Sort
14. uploaded to GitHub with GitHub Desktop

**   To do**

- check for empty or same playlist names
- check the playlists array is not full
- save the playlists to a file
