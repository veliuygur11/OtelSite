using BusinessLayer.Concrate;
using EntityLayer.Concrate;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OtelSite.Controllers
{
    public class YoneticiController : Controller
    {
        UserBL userbl = new UserBL();
        OdaTipiBL odaTipiBL = new OdaTipiBL();
        OtelBL otelBL = new OtelBL();
        RezervasyonBL rezervasyonbl = new RezervasyonBL();

        public async Task<IActionResult> kullanıcıliste()
        {
            var liste = await userbl.Methods.List();
            return View(liste);
        }
        [HttpGet]
        public async Task<IActionResult> KullanıcıDuzenle(int userid)
        {
            var kullanıcı = await userbl.Methods.GetbyId(userid);
            return View(kullanıcı);
        }
        [HttpPost]
        public async Task<IActionResult> KullanıcıDuzenlee(User kullanıcı)
        {
            await userbl.Methods.Edit(kullanıcı);
            return RedirectToAction("Kullanıcıliste");
        }
        [HttpGet]
        public async Task<IActionResult> Kullanıcısil(int userid)
        {
            var kullanıcı = await userbl.Methods.GetbyId(userid);
            await userbl.Methods.Delete(kullanıcı);
            return RedirectToAction("Kullanıcıliste");
        }
        public async Task<IActionResult> yoneticiodalistesi()
        {
            TempData.Keep();
            var odaliste = await otelBL.Methods.List();
            var odatipler = await odaTipiBL.Methods.List();

            var model = odaliste.Select(o => new OdaViewModel
            {
                OdaId = o.OdaId,
                uygunluk = o.Uygunluk,
                Numara = o.Numara,
                OdaTipiAdi = odatipler.FirstOrDefault(ot => ot.OdatipiId == o.Odatipid)?.Name ?? "Bilinmiyor"
            }).ToList();

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiodasil(int id)
        {
            var oda = await otelBL.Methods.GetbyId(id);
            await otelBL.Methods.Delete(oda);
            return RedirectToAction("yoneticiodalistesi");
        }
        public async Task<List<SelectListItem>> getodatip()
        {
            List<SelectListItem> selectList = new List<SelectListItem>();
            var liste = await odaTipiBL.Methods.List();
            foreach (var item in liste)
            {
                SelectListItem p = new SelectListItem();
                p.Text = item.Name;
                p.Value = item.OdatipiId.ToString();
                selectList.Add(p);
            }
            return selectList;
        }
        public async Task<List<SelectListItem>> getkullanıcı()
        {
            List<SelectListItem> selectList = new List<SelectListItem>();
            var liste = await userbl.Methods.List();
            foreach (var item in liste)
            {
                SelectListItem p = new SelectListItem();
                p.Text = item.Name;
                p.Value = item.Userid.ToString();
                selectList.Add(p);
            }
            return selectList;
        }
        public async Task<List<SelectListItem>> getoda()
        {
            List<SelectListItem> selectList = new List<SelectListItem>();
            var liste = await otelBL.Methods.List();
            foreach (var item in liste)
            {
                SelectListItem p = new SelectListItem();
                p.Text = item.Numara.ToString();
                p.Value = item.OdaId.ToString();
                selectList.Add(p);
            }
            return selectList;
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiodaekle()
        {
            ViewBag.getodatipi = getodatip();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> yoneticiodaekle(Odalar oda)
        {
            ViewBag.getodatipi = getodatip();
            oda.Uygunluk = 1;
            await otelBL.Methods.Add(oda);
            return RedirectToAction("yoneticiodalistesi");
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiodaguncelle(int id)
        {
            ViewBag.getodatipi = getodatip();
            var oda = await otelBL.Methods.GetbyId(id);
            return View(oda);
        }
        [HttpPost]
        public async Task<IActionResult> yoneticiodaguncelle(Odalar oda)
        {
            ViewBag.getodatipi = getodatip();
            await otelBL.Methods.Edit(oda);
            return RedirectToAction("yoneticiodalistesi");
        }
        public async Task<IActionResult> yoneticiodatipler()
        {
            var liste = await odaTipiBL.Methods.List();
            return View(liste);
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiodatipsil(int id)
        {
            var oda = await odaTipiBL.Methods.GetbyId(id);
            await odaTipiBL.Methods.Delete(oda);
            return RedirectToAction("yoneticiodatipler");
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiodatipiguncelle(int id)
        {

            var oda = await odaTipiBL.Methods.GetbyId(id);
            return View(oda);
        }
        [HttpPost]
        public async Task<IActionResult> yoneticiodatipiguncelle(Odatipi oda)
        {

            await odaTipiBL.Methods.Edit(oda);
            return RedirectToAction("yoneticiodatipler");
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiodatipiekle()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> yoneticiodaekle(Odatipi oda)
        {
            await odaTipiBL.Methods.Add(oda);
            return RedirectToAction("yoneticiodatipler");
        }
        public async Task<IActionResult> yoneticirezervasyonliste()
        {
            var liste = await rezervasyonbl.Methods.List();
            var kullanıcı = await userbl.Methods.List();
            var odatipler = await odaTipiBL.Methods.List();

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
        public async Task<IActionResult> yoneticiRezervasyonsil(int id)
        {
            var rezervasyon = await rezervasyonbl.Methods.GetbyId(id);
            rezervasyon.Aktif = 0;
            await rezervasyonbl.Methods.Edit(rezervasyon);

            var oda = await otelBL.Methods.GetbyId(rezervasyon.Odaid);
            oda.Uygunluk = 0;
            await otelBL.Methods.Edit(oda);

            return RedirectToAction("yoneticirezervasyonliste");
        }
        [HttpGet]
        public async Task<IActionResult> yoneticiRezervasyonGuncelleme(int id)
        {
            ViewBag.getoda = getoda();
            ViewBag.getkullanıcı = getkullanıcı();
            var rezervasyon = await rezervasyonbl.Methods.GetbyId(id);
            return View(rezervasyon);
        }
        [HttpPost]
        public async Task<IActionResult> yoneticiRezervasyonGuncelleme()
        {
            ViewBag.getoda = getoda();
            ViewBag.getkullanıcı = getkullanıcı();
            return RedirectToAction("yoneticirezervasyonliste");
        }
    }
}
