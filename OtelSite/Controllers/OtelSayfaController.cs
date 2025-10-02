using BusinessLayer.Concrate;
using Microsoft.AspNetCore.Mvc;
using EntityLayer.Concrate;
using System.Runtime.InteropServices;
using System.Text.Json;
namespace OtelSite.Controllers
{
    public class OtelSayfaController : Controller
    {
        OdaTipiBL odatipi = new OdaTipiBL();
        OtelBL otel = new OtelBL();
        UserBL userbl = new UserBL();
        RezervasyonBL RezervasyonBL = new RezervasyonBL();
        public async Task<IActionResult> OtelSayfa()
        {
            ViewBag.liste = await odatipi.Methods.List();
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Rezervasyon()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Rezervasyonn(string ad, string soyad, string tc, DateOnly giristarih, DateOnly cıkıstarih, string yetiskin, string cocuk)
        {
            int yetiskinn = Convert.ToInt32(yetiskin);
            int cocukk = Convert.ToInt32(cocuk);
            User user = new User();
            user.Name = ad;
            user.Surname = soyad;
            user.Tc = Convert.ToInt32(tc);
            await userbl.Methods.Add(user);
            TempData["userid"] = user.Userid;
            TempData["kullanıcıtarih1"] = giristarih.ToString("yyyy-MM-dd");
            TempData["kullanıcıtarih2"] = cıkıstarih.ToString("yyyy-MM-dd");
            List<Odalar> odalar = new List<Odalar>();
            if (yetiskinn == 2 && cocukk == 1)
            {
                odalar = otel.Methods.List().Result.Where(m => m.Odatipid == 3 || m.Odatipid == 5 || m.Odatipid == 6 && m.Uygunluk == 1).ToList();
            }
            else if (yetiskinn == 2 && cocukk == 2)
            {
                odalar = otel.Methods.List().Result.Where(m => m.Odatipid == 4 || m.Odatipid == 5 || m.Odatipid == 6 && m.Uygunluk == 1).ToList();
            }
            else if (yetiskinn >= 2 && cocukk >= 2)
            {
                odalar = otel.Methods.List().Result.Where(m => m.Odatipid == 4 || m.Odatipid == 5 || m.Odatipid == 6 && m.Uygunluk == 1).ToList();
            }
            else if (yetiskinn >= 1 && cocukk == 0)
            {
                odalar = otel.Methods.List().Result.Where(m => m.Odatipid == 1 || m.Odatipid == 5 || m.Odatipid == 6 && m.Uygunluk == 1).ToList();
            }
            string odalarJson = JsonSerializer.Serialize(odalar);
            TempData["odaliste"] = odalarJson;
            return RedirectToAction("RezervasyonSonuc");
        }
        [HttpGet]
        public async Task<IActionResult> RezervasyonSonuc()
        {
            // TempData'dan JSON string olarak alıyoruz
            var odalarJson = TempData["odaliste"] as string;

            // Deserialize edip listeye çeviriyoruz
            List<Odalar> odalar = null;
            if (!string.IsNullOrEmpty(odalarJson))
            {
                odalar = JsonSerializer.Deserialize<List<Odalar>>(odalarJson);
            }

            // Tarihleri ViewBag'e atıyoruz
            ViewBag.giristarihi = TempData["kullanıcıtarih1"];
            ViewBag.cıkıstarihi = TempData["kullanıcıtarih2"];

            TempData.Keep(); // TempData içeriğini tutmaya devam etmek için

            // View'a listeyi gönderiyoruz
            return View(odalar);
        }
        [HttpPost]
        public async Task<IActionResult> RezervasyonSonucc(int id, string giristarihi, string cıkıstarihi)
        {
            int userid = Convert.ToInt32(TempData["userid"]);
            Rezervasyon rezervasyon = new Rezervasyon();
            rezervasyon.Odaid = id;
            rezervasyon.Giris = DateOnly.Parse(giristarihi);
            rezervasyon.Cıkıs = DateOnly.Parse(cıkıstarihi);
            rezervasyon.Userid = userid;
            rezervasyon.Aktif = 1;
            await RezervasyonBL.Methods.Add(rezervasyon);
            TempData.Keep();
            return RedirectToAction("OtelSayfa");
        }
    }
}
