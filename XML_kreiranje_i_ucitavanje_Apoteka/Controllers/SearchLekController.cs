using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Serialization;
using XML_kreiranje_i_ucitavanje_Apoteka.Models;

namespace XML_kreiranje_i_ucitavanje_Apoteka.Controllers
{
    public class SearchLekController : Controller
    {


        public ActionResult Index(string naziv, string kategorija)
        {
            string path = Server.MapPath("~/App_Data/lekovi.xml");
            List<Lek> lista = new List<Lek>();
            var serializer = new XmlSerializer(typeof(List<Lek>));
            if (System.IO.File.Exists(path))
            {
                using (var reader = new StreamReader(path))
                {
                    lista = (List<Lek>)serializer.Deserialize(reader);
                }
            }

            if (!string.IsNullOrEmpty(naziv))
            {
                lista = lista.Where(l => l.Naziv.ToLower().Contains(naziv.ToLower())).ToList();
            }

            if (!string.IsNullOrEmpty(kategorija))
            {
                lista = lista.Where(l => l.Kategorija.ToLower().Contains(kategorija.ToLower())).ToList();
            }

            ViewBag.Naziv = naziv;
            ViewBag.Kategorija = kategorija;

            return View(lista);
        }
    }
}