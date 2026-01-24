using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Siniflar;

namespace TravelTripProject.Controllers
{
    public class IletisimController : Controller
    {
        Context c = new Context();

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
     
        public ActionResult MesajGonder(iletisim k)
        {
            // Veritabanına ekleme işlemi
            c.iletisims.Add(k);
            c.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}