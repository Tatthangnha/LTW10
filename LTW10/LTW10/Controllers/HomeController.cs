using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW10.Models;

namespace LTW10.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        QLDonHangSachEntities data = new QLDonHangSachEntities();
        public ActionResult Index()
        {
            List<tbl_SanPham> sp = data.tbl_SanPham.Where(s => s.SoLuongTon > 0).ToList();

            return View(sp);
        }
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DangNhap(FormCollection col)
        {
            string ten = col["txtName"];
            string mk = col["txtPass"];

            // Now use the variables inside the query
            tbl_KhachHang kh = data.tbl_KhachHang
                .FirstOrDefault(k => k.TenKH == ten && k.MatKhau == mk);
            if (kh != null)
            {
                Session["kh"] = kh;
                return RedirectToAction("Index");
            }
            return View();
        }
         public ActionResult ThemMatHang(int msp)
        {
            GioHang gio = Session["gh"] as GioHang;

            if (gio == null)//chua co
            {
                gio = new GioHang();
            }

            int kq = gio.Them(msp);

            if(kq == 1)
            {
                Session["gh"] = gio;
                return RedirectToAction("Index");
            }

            return View();
        }
         public ActionResult XemGioHang()
         {
             GioHang gh = (GioHang)Session["gh"];
             return View(gh);
         }
        public ActionResult DangXuat()
        {
            Session["kh"] = null;
            return RedirectToAction("Index");
        }
        [HttpPost]
        //LuuDonHang
        public ActionResult LuuDonHang(string txtNgayHenGiao)
        {
            tbl_KhachHang khach = Session["kh"] as tbl_KhachHang;

            if (khach == null)//chua dang nhap
            {
                return RedirectToAction("DangNhap");
            }
            else//dang nhap thanh cong
            {
                GioHang gio = Session["gh"] as GioHang;
                if (gio == null || gio.TongSLHang() == 0)//chua chon mat hang
                {
                    return RedirectToAction("XemGioHang");
                }
                else//co san pham trong gio
                {
                    //luu 1 dong tin vao bang HoaDon
                    tbl_HoaDon hd = new tbl_HoaDon();
                    hd.NgayHoaDon = DateTime.Now;
                    hd.MaKH = khach.MaKhachHang;
                    hd.NgayGiao = DateTime.Parse(txtNgayHenGiao);

                    data.tbl_HoaDon.Add(hd);
                    data.SaveChanges();
                    //luu nhieu tin vao bang chi tiet hoa don
                    foreach (CardItem sp in gio.lst)
                    {
                        tbl_ChiTiet ct = new tbl_ChiTiet();
                        ct.MaHD = hd.MaHoaDon;
                        ct.MaSP = sp.iMaSach;
                        ct.SoLuong = sp.iSoLuong;
                        data.tbl_ChiTiet.Add(ct);
                        data.SaveChanges();
                    }
                    Session["gh"] = null;

                    TempData["SuccessMessage"] = "Don hang cua quy khac da duoc chung toi ghi nhan. Chung toi se lien he quy khach trong thoi giansom nhat va giao hang dung hen ❤️";

                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult XoaGioHang()
        {
            // Xóa giỏ hàng trong session
            Session["gh"] = null;

            // Sau khi xóa, quay về trang xem giỏ hàng hoặc trang chủ
            return RedirectToAction("XemGioHang");
        }
        [HttpPost]
        public ActionResult XoaGioHang_()
        {
            Session["gh"] = null;
            return RedirectToAction("XemGioHang");
        }


    }
}
