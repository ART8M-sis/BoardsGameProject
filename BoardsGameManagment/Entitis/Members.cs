using System;
using System.Collections.Generic;
using System.Text;

namespace BoardsGameManagment.Entitis
{
    public class Members
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime JoinDate { get; set; }
        public ICollection<Sessions> Sessions { get; set; } = new List<Sessions>();
    }
}
