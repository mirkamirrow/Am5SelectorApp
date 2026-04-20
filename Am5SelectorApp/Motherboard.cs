using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Am5SelectorApp
{
    public class Motherboard
    {
        public string Znacka { get; set; }
        public string Model { get; set; }
        public string Chipset { get; set; } 
        public string Format { get; set; }  
        public int Sloty { get; set; }      
        public bool Chladic { get; set; }
        public bool WiFi { get; set; }
        public double Cena { get; set; }
    }
}
