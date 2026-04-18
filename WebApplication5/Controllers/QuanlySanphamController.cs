using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5.Models;

namespace WebApplication5.Controllers
{
    public class QuanlySanphamController : Controller
    {
        public List<Sanpham> danhsach;

        public QuanlySanphamController() 
        {
            danhsach = new List<Sanpham>
            {
                new Sanpham("S01", "San pham 1", 10, 100, 0),
                new Sanpham("S02", "San pham 2", 20, 120, 1),
                new Sanpham("S03", "San pham 3", 15, 200, 1),
                new Sanpham("S04", "San pham 4", 30, 150, 0),
                new Sanpham("S05", "San pham 5", 20, 50, 1),

            };
        }


        // GET: QuanlySanpham
        public ActionResult Index()
        {
            ViewBag.ds1 = danhsach.Where(sp => sp.giatien > 100).ToList();
            ViewBag.ds2 = danhsach.Where(sp => sp.giamgia == 1).ToList();
            return View();
        }

        [HttpGet]
        public ActionResult Input()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Output(Sanpham sanpham)
        {
            return View(sanpham);
        }
    }
}