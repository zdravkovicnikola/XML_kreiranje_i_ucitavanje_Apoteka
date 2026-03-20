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
    public class LekController : Controller
    {
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Lek lek)
        {
            List<Lek> lista = new List<Lek>();
            string path = Server.MapPath("~/App_Data/lekovi.xml");

            var serializer = new XmlSerializer(typeof(List<Lek>));

            if (System.IO.File.Exists(path))
            {
                using (var reader = new StreamReader(path))
                {
                    lista = (List<Lek>)serializer.Deserialize(reader);
                }
            }

            lista.Add(lek);

            using (var writer = new StreamWriter(path))
            {
                serializer.Serialize(writer, lista);
            }

            ViewBag.Poruka = "Lek je uspešno sačuvan!";
            return View();
        }
    }
}
