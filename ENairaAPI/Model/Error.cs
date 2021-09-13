using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Model
{
    public class Location
    {
        public int Column { get; set; }
        public int Line { get; set; }
    }

    public class Error
    {
        public List<Location> Locations { get; set; }
        public string Message { get; set; }
        public List<string> Path { get; set; }
    }

 
}
