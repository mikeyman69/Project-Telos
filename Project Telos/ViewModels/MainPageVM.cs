using Project_Telos.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Telos.ViewModels
{
    internal class MainPageVM
    {
        public ObservableCollection<GoalEntryList> GoalItemCollection { get; } = new ObservableCollection<GoalEntryList> { };

    }
}
