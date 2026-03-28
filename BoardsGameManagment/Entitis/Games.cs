using System;
using System.Collections.Generic;
using System.Text;

namespace BoardsGameManagment.Entitis
{
    public class Games
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }

        public List<Sessions> Sessions { get; set; }
    }
}
