using System;
using System.Collections.Generic;
using System.Text;

namespace Notateczki.Models
{
    public class Notatki
    {
        public string Tytul { get; set; }
        public string Tresc { get; set; }
        public DateTime Data { get; set; }

        public Notatki()
        {
            Tytul = "";
            Tresc = "";
            Data = DateTime.Today;
        }
    }
}