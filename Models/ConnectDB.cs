using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using LTW_Tuan6_DoNhatTruong_2001207208.Models;
using System.Configuration;
using System.Data.SqlClient;
namespace LTW_Tuan6_DoNhatTruong_2001207208.Models
{
    public class ConnectDB
    {
        static string conn = ConfigurationManager.ConnectionStrings["QL_NHASACH"].ConnectionString;
        SqlConnection conn2 = new SqlConnection(conn);

        public List<Loai> listLoai = new List<Loai>();
        public List<SanPham> listSanPham = new List<SanPham>();
        public ConnectDB()
        {
            XuatLoai();
            XuatSanPham();
        }
        public void XuatLoai()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Loai", conn2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                Loai l = new Loai();
                l.maLoai = dr["MaLoai"].ToString();
                l.tenLoai = dr["TenLoai"].ToString();
                listLoai.Add(l);
            }
        }
        public void XuatSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from SanPham", conn2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach(DataRow dr in dt.Rows)
            {
                SanPham sp = new SanPham();
                sp.maSP = dr["MaSP"].ToString();
                sp.tenSP = dr["TenSP"].ToString();
                sp.maLoai = dr["MaLoai"].ToString();
                sp.maNSX = dr["MaNSX"].ToString() ;
                sp.gia = float.Parse(dr["Gia"].ToString());
                sp.ghiChu = dr["GhiChu"].ToString();
                sp.hinh = dr["Hinh"].ToString();
                listSanPham.Add(sp);
                
            }
        }
    }
}