using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Tuan6_DoNhatTruong_2001207208.Models;
namespace LTW_Tuan6_DoNhatTruong_2001207208.Controllers
{
    public class SanPhamController : Controller
    {
        ConnectDB connectDB = new ConnectDB();


        // GET: SanPham
        public ActionResult Index()
        {
            List<SanPham> sp = connectDB.listSanPham;
            return View(sp);
        }
        public ActionResult ChiTietSanPham(string id)
        {
            var ds = connectDB.listSanPham.Where(x => x.maLoai == id).ToList();
            return View(ds); 
        }
        public ActionResult Detail(string id)
        {
            SanPham sp = connectDB.listSanPham.FirstOrDefault(x => x.maSP == id);
            return View(sp);
        }
    }
}