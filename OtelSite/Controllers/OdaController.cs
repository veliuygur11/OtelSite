using BusinessLayer.Concrate;
using Microsoft.AspNetCore.Mvc;
using EntityLayer.Concrate;
namespace OtelSite.Controllers
{
    public class OdaController : Controller
    {
        OtelBL OtelBL = new OtelBL();
        OdaTipiBL OdaTipiBL = new OdaTipiBL();
        public async Task<IActionResult> Odaliste()
        {
            TempData.Keep();
            var odaliste = await OtelBL.Methods.List();
            var odatipler = await OdaTipiBL.Methods.List();

            var model = odaliste.Select(o => new OdaViewModel
            {
                OdaId = o.OdaId,
                uygunluk=o.Uygunluk,
                Numara = o.Numara,
                OdaTipiAdi = odatipler.FirstOrDefault(ot => ot.OdatipiId == o.Odatipid)?.Name ?? "Bilinmiyor"
            }).ToList();

            return View(model);
        }
        [HttpGet]
        public IActionResult rezervasyonid(int id)
        {
            TempData.Keep();
            TempData["odaid"]= id;
            return RedirectToAction("rezervasyonekleme", "Rezervasyon");
        }
    }
}
