using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelTripProject.Models.Siniflar;

namespace TravelTripProject.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        // GET: Admin
        Context c = new Context();
       
        public ActionResult Index()
        {
            var degerler = c.Blogs.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniBlog()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniBlog(Blog blog)
        {
            c.Blogs.Add(blog);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult BlogSil(int id)
        {
            var degerler = c.Blogs.Find(id);
            c.Blogs.Remove(degerler);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult BlogGetir(int id)
        {
            var deger= c.Blogs.Find(id);
            return View("BlogGetir",deger);
        }
        [HttpPost]
        public ActionResult BlogGuncelle(Blog b)
        {
            var blg = c.Blogs.Find(b.ID);

            blg.Aciklama = b.Aciklama;
            blg.Baslik = b.Baslik;
            blg.BlogImage = b.BlogImage;
            blg.Tarih = b.Tarih;

            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult YorumListesi()
        {
            var yorumlar = c.Yorumlars.ToList();
            return View(yorumlar);  
        }
        public ActionResult YorumSil(int id)
        {
            var b= c.Yorumlars.Find(id);
            c.Yorumlars.Remove(b); 
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }
    
        public ActionResult YorumGetir(int id)
        {
            var yr = c.Yorumlars.Find(id);
            return View("YorumGetir", yr);
        }

       
        [HttpPost]
        public ActionResult YorumGuncelle(Yorumlar y)
        {
            var yrm = c.Yorumlars.Find(y.ID);

        
            yrm.KullaniciAdi = y.KullaniciAdi;
            yrm.Mail = y.Mail;
            yrm.Yorum = y.Yorum;

            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }
        
        public ActionResult HakkimizdaListesi()
        {
            var degerler = c.Hakkimizdas.ToList();
            return View(degerler);
        }

        
        public ActionResult HakkimizdaGetir(int id)
        {
            var h = c.Hakkimizdas.Find(id);
            return View("HakkimizdaGetir", h);
        }

       
        [HttpPost]
        public ActionResult HakkimizdaGuncelle(Hakkimizda h)
        {
            var hak = c.Hakkimizdas.Find(h.ID);
            hak.FotoUrl = h.FotoUrl;
            hak.Aciklama = h.Aciklama;
            c.SaveChanges();
            return RedirectToAction("HakkimizdaListesi");
        }
       

        public ActionResult IletisimListesi()
        {
            
            var mesajlar = c.iletisims.ToList();
            return View(mesajlar);
        }

        public ActionResult IletisimSil(int id)
        {
            
            var b = c.iletisims.Find(id);
            c.iletisims.Remove(b);
            c.SaveChanges();
            return RedirectToAction("IletisimListesi");
        }
    }
}