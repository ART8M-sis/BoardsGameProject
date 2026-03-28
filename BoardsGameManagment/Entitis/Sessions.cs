using System;
using System.Collections.Generic;
using System.Text;

namespace BoardsGameManagment.Entitis
{
    public class Sessions
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public DateTime Date { get; set; }
        public int DurationMinutes { get; set; }
        public Games Game { get; set; }
        public ICollection<Members> Members { get; set; } = new List<Members>();
    }
}
