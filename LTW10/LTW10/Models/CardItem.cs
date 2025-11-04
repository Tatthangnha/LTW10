using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LTW10.Models;

namespace LTW10.Models
{
    public class CardItem
    {
        public int iMaSach { get; set; }
        public string sTenSach { get; set; }
        public string sAnhBia { get; set; }
        public double dDonGia { get; set; }
        public int iSoLuong { get; set; }
        public double ThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }
        QLDonHangSachEntities data = new QLDonHangSachEntities();
        public CardItem(int MaSach)
        {
            tbl_SanPham sach = data.tbl_SanPham.Single(n => n.MaSanPham == MaSach);
            if (sach != null)
            {
                iMaSach = MaSach;
                sTenSach = sach.TenSP;
                sAnhBia = sach.HinhAnh;
                dDonGia = double.Parse(sach.DonGia.ToString());
                iSoLuong = 1;
            }
        }

    }
    public class GioHang
    {
        public List<CardItem> lst;
        public GioHang()
        {
            lst = new List<CardItem>();
        }
        public GioHang(List<CardItem> lstGH)
        {
            lst = lstGH;
        }
        //Tinh so mat hang
        public int SoMatHang()
        {
            return lst.Count;
        }
        //Tinh tong so luong mat hang
        public int TongSLHang()
        {
            return lst.Sum(n => n.iSoLuong);
        }
        //Tinh tong thanh tien
        public double TongThanhTien()
        {
            return lst.Sum(n => n.ThanhTien);
        }
        public int Them(int iMaSach)
        {
            CardItem sanpham = lst.Find(n => n.iMaSach == iMaSach);
            if (sanpham == null)
            {
                CardItem sach = new CardItem(iMaSach);
                if (sach == null)
                    return -1;

                lst.Add(sach);
            }
            else
            {
                sanpham.iSoLuong++;
            }
            return 1;
        }
    }
}