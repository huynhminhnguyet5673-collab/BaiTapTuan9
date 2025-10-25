using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;
using Ltweb09_ThongTinHangHoa.Models;

namespace Ltweb09_ThongTinHangHoa.Controllers
{
    public class DanhSachMucController : Controller
    {
        Model1 data = new Model1();
        // GET: DanhSachMuc

        public ActionResult Index()
        {
            List<SACH> dsSach = data.SACHes.ToList();
            return View("Index",dsSach);

        }

        // 📘 Hiển thị form thêm mới
        [HttpGet]
        public ActionResult ThemMoi()
        {
            return RedirectToAction("ThemMoiSach");
        }
        [HttpGet]
        public ActionResult ThemMoiSach()
        {
            ViewBag.MaCD = new SelectList(data.CHUDEs.OrderBy(c => c.TenCD), "MaCD", "TenCD");
            ViewBag.MaNXB = new SelectList(data.NHAXUATBANs.OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
            return View();
        }

        // 📘 Xử lý thêm sách mới
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemMoiSach(SACH sach, HttpPostedFileBase fileUpload)
        {
            ViewBag.MaCD = new SelectList(data.CHUDEs.OrderBy(c => c.TenCD), "MaCD", "TenCD");
            ViewBag.MaNXB = new SelectList(data.NHAXUATBANs.OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");

            // ❗ Kiểm tra có chọn ảnh không
            if (fileUpload == null)
            {
                ViewBag.Thongbao = "Vui lòng chọn ảnh bìa!";
                return View();
            }

            if (ModelState.IsValid)
            {
                // Lấy tên file và đường dẫn lưu
                var fileName = Path.GetFileName(fileUpload.FileName);
                var path = Path.Combine(Server.MapPath("~/Hinhanhsanpham"), fileName);

                // Kiểm tra ảnh đã tồn tại chưa
                if (System.IO.File.Exists(path))
                {
                    ViewBag.Thongbao = "Hình ảnh đã tồn tại!";
                    return View();
                }

                // Lưu file ảnh
                fileUpload.SaveAs(path);
                sach.AnhBia = fileName;

                // Lưu vào CSDL
                data.SACHes.Add(sach);
                data.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(sach);
        }
        public ActionResult ChiTietSach(string id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MaSach == id);



            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            ViewBag.MaSach = sach.MaSach;
            return View(sach);
        }
        [HttpGet]
        public ActionResult XoaSach(string id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MaSach == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            ViewBag.MaSach = sach.MaSach;
            return View(sach);
        }
        [HttpPost, ActionName("Xoasach")]
        public ActionResult XacNhanXoa(string id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {

                Response.StatusCode = 404;
                return null;
            }
            data.SACHes.Remove(sach);
            data.SaveChanges();
            ViewBag.MaSach = sach.MaSach;
            return RedirectToAction("Index");
        }
        [HttpGet]
        
        public ActionResult SuaSach(string id)
        {
            var sach = data.SACHes.SingleOrDefault(s => s.MaSach.Equals(id));
            if (sach == null)
            {
                return HttpNotFound();
            }
            return View(sach);
        }
        //chức năng cập nhật
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SuaSach(SACH sach, HttpPostedFileBase fileUpload)
        {
            if (ModelState.IsValid)
            {
                //nếu người dùng chọn ảnh bìa
                if (fileUpload != null)
                {
                    //lấy tên file
                    var fileName = Path.GetFileName(fileUpload.FileName);
                    //lấy đường dẫn lưu file
                    var path = Path.Combine(Server.MapPath("~/Hinhanhsanpham"), fileName);
                    //kiểm tra hình ảnh đã tồn tại chưa
                    if (System.IO.File.Exists(path))
                    {
                        ViewBag.Thongbao = "Hình ảnh đã tồn tại";
                        return View();
                    }
                    else
                    {
                        //lưu tên file vào csdl
                        fileUpload.SaveAs(path);
                        sach.AnhBia = fileName;
                    }
                }
                //cập nhật vào csdl
                data.Entry(sach).State = System.Data.Entity.EntityState.Modified;
                data.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sach);

        }
    }
}