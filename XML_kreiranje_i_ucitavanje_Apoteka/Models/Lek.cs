using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace XML_kreiranje_i_ucitavanje_Apoteka.Models
{
    public class Lek
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Kategorija { get; set; }
        public int Kolicina { get; set; }
    }
}