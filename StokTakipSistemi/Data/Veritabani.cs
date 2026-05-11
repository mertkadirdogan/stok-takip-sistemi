using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Windows.Forms;

namespace StokTakipSistemi.Data
{
    public class Veritabani
    {
        private readonly string _baglantiCumlesi;

        public Veritabani()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            _baglantiCumlesi = config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(_baglantiCumlesi);
        }


        public bool GirisKontrol(string kullaniciAdi, string sifre, out string rol)
        {
            rol = "";

            try
            {
                using (SqlConnection baglanti = BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT Rol 
                        FROM Kullanici 
                        WHERE KullaniciAdi = @adi 
                        AND KullaniciSifre = @sifre";

                    using (SqlCommand cmd = new SqlCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@adi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);

                        object sonuc = cmd.ExecuteScalar();

                        if (sonuc != null)
                        {
                            rol = sonuc.ToString();
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası:\n" + ex.Message);
                return false;
            }
        }
        public DataTable KullaniciListele()
        {
            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            string sql = @"SELECT 
                   KullaniciId,
                   KullaniciAdi,
                   Rol
                   FROM Kullanici";

            SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public bool KullaniciEkle(string kullaniciAdi, string sifre, string rol)
        {
            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            string sql = @"INSERT INTO Kullanici (KullaniciAdi, KullaniciSifre, Rol)
                   VALUES (@adi, @sifre, @rol)";

            using SqlCommand cmd = new SqlCommand(sql, baglanti);
            cmd.Parameters.AddWithValue("@adi", kullaniciAdi);
            cmd.Parameters.AddWithValue("@sifre", sifre);
            cmd.Parameters.AddWithValue("@rol", rol);

            return cmd.ExecuteNonQuery() > 0;
        }
        public bool KullaniciSil(int kullaniciId)
        {
            try
            {
                using (SqlConnection baglanti = BaglantiOlustur())
                {
                    baglanti.Open();

                    string sql = "DELETE FROM Kullanici WHERE KullaniciId = @id";
                    using SqlCommand cmd = new SqlCommand(sql, baglanti);
                    cmd.Parameters.AddWithValue("@id", kullaniciId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme Hatası:\n" + ex.Message);
                return false;
            }
        }
        public int AdminSayisiGetir()
        {
            using SqlConnection baglanti = BaglantiOlustur();
            baglanti.Open();

            string sql = "SELECT COUNT(*) FROM Kullanici WHERE Rol = 'ADMIN'";
            using SqlCommand cmd = new SqlCommand(sql, baglanti);

            return (int)cmd.ExecuteScalar();
        }

    }
}
