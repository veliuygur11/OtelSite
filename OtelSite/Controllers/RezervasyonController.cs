using BusinessLayer.Concrate;
using EntityLayer.Concrate;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace OtelSite.Controllers
{
    public class RezervasyonController : Controller
    {
        RezervasyonBL Rezervasyon = new RezervasyonBL();
        OtelBL OtelBL = new OtelBL();
        UserBL UserBL = new UserBL();
        OdaTipiBL OdaTipiBL = new OdaTipiBL();
        public async Task<IActionResult> rezervasyonliste()
        {
            TempData.Keep();
            var liste = await Rezervasyon.Methods.List();
            var kullanıcı = await UserBL.Methods.List();
            var odatipler = await OdaTipiBL.Methods.List();

            var model = liste.Select(o => new Rezervasyonviewmodel
            {
                rezervasyonid = o.RezervasyonId,
                giris = o.Giris,
                cıkıs = o.Cıkıs,
                aktif = o.Aktif,
                username = kullanıcı.FirstOrDefault(m => m.Userid == o.Userid)?.Name ?? "bilinmiyor",
                tc = kullanıcı.FirstOrDefault(m => m.Userid == o.Userid)?.Tc ?? 0,
                odatipi = odatipler.FirstOrDefault(m => m.OdatipiId == o.Odaid)?.Name ?? "bilinmiyor"
            }).ToList();

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> rezervasyonekleme()
        {
            TempData.Keep();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> rezervasyonekleme(Rezervasyon rezervasyon)
        {
            TempData.Keep();
            int userid = Convert.ToInt32(TempData["kullanıcıid"]);
            int odaid = Convert.ToInt32(TempData["odaid"]);
            rezervasyon.Userid = Convert.ToInt32(userid);
            rezervasyon.Odaid = Convert.ToInt32(odaid);
            rezervasyon.Aktif = 1;
            await Rezervasyon.Methods.Add(rezervasyon);
            var oteloda = await OtelBL.Methods.GetbyId(odaid);
            oteloda.Uygunluk = 0;
            await OtelBL.Methods.Edit(oteloda);
            return RedirectToAction("rezervasyonliste");
        }
        [HttpGet]
        public async Task<IActionResult> odemeekranı(int id)
        {
            TempData.Keep();
            TempData["rezervasyonid"]=id;
            return RedirectToAction("OdemeEkle", "Odeme");
        }
    }
}
