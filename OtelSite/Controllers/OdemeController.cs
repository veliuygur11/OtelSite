using BusinessLayer.Concrate;
using EntityLayer.Concrate;
using Microsoft.AspNetCore.Mvc;

namespace OtelSite.Controllers
{
    public class OdemeController : Controller
    {
        OdemeBL odemebl = new OdemeBL();
        RezervasyonBL rezervasyonbl = new RezervasyonBL();
        OtelBL otelbl = new OtelBL();   

        [HttpGet]
        public async Task<IActionResult> OdemeEkle()
        {
            TempData.Keep();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> OdemeEkle(Odeme odeme)
        {
            TempData.Keep();
            int rezervasyonid = Convert.ToInt32(TempData["rezervasyonid"]);
            int userid = Convert.ToInt32(TempData["kullanıcıid"]);
            odeme.Userid = userid;
            odeme.Rezervasyonid = rezervasyonid;
            await odemebl.Methods.Add(odeme);
            var rezervasyon = await rezervasyonbl.Methods.GetbyId(rezervasyonid);
            var odalar = await otelbl.Methods.GetbyId(rezervasyon.Odaid);
            odalar.Uygunluk = 1;
            await otelbl.Methods.Edit(odalar);
            return RedirectToAction("OdemeListe");
        }
        [HttpGet]
        public async Task<IActionResult> OdemeListe()
        {
            TempData.Keep();
            var liste = await odemebl.Methods.List();
            return View(liste);

        }
    }
}
