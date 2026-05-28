using System.Collections.Generic;

namespace HW2.Models
{
    public class Game
    {
        public int Id1 { get; set; }
        public string Name1 { get; set; }
        public string SteamUrl1 { get; set; }
        public string Image1 { get; set; }
        public string ReleaseDate1 { get; set; }
        public string ReviewSummary1 { get; set; }
        public int Price1 { get; set; }
        public List<string> Tags1 { get; set; } = new List<string>();
        public bool Windows1 { get; set; }
        public bool Mac1 { get; set; }
        public bool Linux1 { get; set; }

        public Game() { }
    }
}