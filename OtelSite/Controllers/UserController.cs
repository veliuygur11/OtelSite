using BusinessLayer.Concrate;
using EntityLayer.Concrate;
using Microsoft.AspNetCore.Mvc;

namespace OtelSite.Controllers
{
    public class UserController : Controller
    {
        UserBL user = new UserBL();
        [HttpGet]
        public IActionResult KullanıcıGiris()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> KullanıcıGiriss(User kullanıcı)
        {
            await user.Methods.Add(kullanıcı);
            return RedirectToAction("Kullanıcıliste");
        }
        [HttpGet]
        public async Task<IActionResult> Kullanıcıliste()
        {
            var liste = await user.Methods.List();
            return View(liste);
        }
     
        [HttpGet]
        public async Task<IActionResult> kullanıcıtemp(int userid)
        {
            TempData["kullanıcıid"] = userid;
            return RedirectToAction("Odaliste","Oda");
        }
    }
}
