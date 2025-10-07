using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Tuan6_DoNhatTruong_2001207208.Models;
namespace LTW_Tuan6_DoNhatTruong_2001207208.Controllers
{
    public class HomeController : Controller
    {
        ConnectDB cn = new ConnectDB();
        // GET: Home
        public ActionResult Index()
        {
            return View();

        }
        public PartialViewResult ListLoaiSanPham()
        {
            List<Loai> loais = cn.listLoai;
            return PartialView("~/Views/Shared/_PartialPage_LoaiSanPham.cshtml",  loais);
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }
        public ActionResult Table()
        {
            return View();
        }
    }
}