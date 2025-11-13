using System.Security.Cryptography.X509Certificates;

namespace TumakovHW.Song
{
    internal class Song
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public Song? Prev { get; set; }
        public Song() 
        {
            Name = string.Empty;
            Author = string.Empty;
            Prev = null;
        }
        public Song(string name, string author) 
        {
            Name = name;
            Author = author;
            Prev = null;
        }
        public Song(string name, string author, Song prevSong) 
        {
            Name = name;
            Author = author;
            Prev = prevSong;
        }

        public void SetInfo(Song song)
        {
            Console.WriteLine("введите название и автора");
            Name = Console.ReadLine();
            Author = Console.ReadLine();
            Prev = song;
        }
        public string Title()
        {
            return Name + ' ' + Author;
        }
        public bool Equals (object another)
        {
            var anotherSong = another as Song;
            if (another != null)
            {
                return Name == anotherSong.Name && Author == anotherSong.Author;
            }
            else
            {
                return false;
            }
        }
    }
}
