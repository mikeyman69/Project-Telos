using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Telos.Models
{
    public class GoalEntryItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Goal { get; set; }

        public string Details { get; set; }
        public string Type { get; set; }

        public DateTime DateCreated { get; set; }
        public DateTime DateCompleted { get; set; }
    }

}
