using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using systemConsult.Models.Repositories;

namespace systemConsult.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILojaEspricioRepository _lojaEspricioRepository;

        public HomeController (LojaEspricioRepository lojaEspricioRepository)
        {
            _lojaEspricioRepository = lojaEspricioRepository;
        }
        public ActionResult Index()
        {
            var Loja = _lojaEspricioRepository.GetAllClients();
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}