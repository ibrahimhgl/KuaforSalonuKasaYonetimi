// Toplam gelir - Tarih parametreliusing System;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

public class DatabaseHelper
{
    private string connectionString = "Server=.;Database=KuaforSalonDB;Trusted_Connection=True;";

    public SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }

    // Usta ekleme
    public void AddUsta(string ad, bool isPatron)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Ustalar (Ad, IsPatron, ToplamKazanc) VALUES (@Ad, @IsPatron, 0)", conn);
            cmd.Parameters.AddWithValue("@Ad", ad);
            cmd.Parameters.AddWithValue("@IsPatron", isPatron);
            cmd.ExecuteNonQuery();
        }
    }

    // Usta silme (cascade delete ile ilgili işlemleri de siler)
    public void DeleteUsta(int ustaId)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                // Önce usta ile ilgili işlemleri sil
                SqlCommand cmd1 = new SqlCommand(
                    "DELETE FROM Islemler WHERE UstaId = @UstaId", conn, tran);
                cmd1.Parameters.AddWithValue("@UstaId", ustaId);
                cmd1.ExecuteNonQuery();

                // Sonra ustayı sil
                SqlCommand cmd2 = new SqlCommand(
                    "DELETE FROM Ustalar WHERE Id = @UstaId", conn, tran);
                cmd2.Parameters.AddWithValue("@UstaId", ustaId);
                cmd2.ExecuteNonQuery();

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }

    // Ustaları getir
    public DataTable GetUstalar()
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Ad FROM Ustalar ORDER BY Ad", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // İşlem ekleme
    public void AddIslem(int ustaId, string islemTipi, string aciklama, decimal tutar)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Islemler (UstaId, IslemTipi, Aciklama, Tutar, Tarih) " +
                "VALUES (@UstaId, @IslemTipi, @Aciklama, @Tutar, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@UstaId", ustaId);
            cmd.Parameters.AddWithValue("@IslemTipi", islemTipi);
            cmd.Parameters.AddWithValue("@Aciklama", aciklama);
            cmd.Parameters.AddWithValue("@Tutar", tutar);
            cmd.ExecuteNonQuery();
        }
    }

    // Gider ekleme
    public void AddGider(string aciklama, decimal tutar)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Giderler (Aciklama, Tutar, Tarih) VALUES (@Aciklama, @Tutar, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@Aciklama", aciklama);
            cmd.Parameters.AddWithValue("@Tutar", tutar);
            cmd.ExecuteNonQuery();
        }
    }

    // İşlem silme (audit log ile) - Tablo bazında
    public void DeleteIslemByTable(int islemId, string silenKisi, string aciklama, decimal tutar, string tabloAdi)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                // Önce silme kaydını audit tablosuna ekle
                SqlCommand auditCmd = new SqlCommand(
                    "INSERT INTO SilinmisIslemler (OriginalIslemId, Aciklama, Tutar, SilenKisi, SilmeTarihi, TabloAdi) " +
                    "VALUES (@IslemId, @Aciklama, @Tutar, @SilenKisi, GETDATE(), @TabloAdi)", conn, tran);
                auditCmd.Parameters.AddWithValue("@IslemId", islemId);
                auditCmd.Parameters.AddWithValue("@Aciklama", aciklama);
                auditCmd.Parameters.AddWithValue("@Tutar", tutar);
                auditCmd.Parameters.AddWithValue("@SilenKisi", silenKisi);
                auditCmd.Parameters.AddWithValue("@TabloAdi", tabloAdi);
                auditCmd.ExecuteNonQuery();

                // Hangi tablodan silineceğini belirle ve sil
                string deleteQuery = "";
                switch (tabloAdi.ToLower())
                {
                    case "islemler":
                        deleteQuery = "DELETE FROM Islemler WHERE Id = @IslemId";
                        break;
                    case "giderler":
                        deleteQuery = "DELETE FROM Giderler WHERE Id = @IslemId";
                        break;
                    case "postransfer":
                        deleteQuery = "DELETE FROM PosTransfer WHERE Id = @IslemId";
                        break;
                    default:
                        throw new Exception("Geçersiz tablo adı: " + tabloAdi);
                }

                SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, tran);
                deleteCmd.Parameters.AddWithValue("@IslemId", islemId);
                deleteCmd.ExecuteNonQuery();

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }

    // Tüm işlemleri getir (gelir + gider + pos) - Tarih parametreli
    public DataTable GetTumIslemler(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            string query = @"
                SELECT 
                    i.Id,
                    u.Ad as UstaAd,
                    i.IslemTipi,
                    i.Aciklama,
                    i.Tutar,
                    i.Tarih,
                    'Islemler' as TabloAdi
                FROM Islemler i
                INNER JOIN Ustalar u ON i.UstaId = u.Id
                WHERE CAST(i.Tarih AS DATE) = @Tarih
                
                UNION ALL
                
                SELECT 
                    g.Id,
                    'SİSTEM' as UstaAd,
                    'Gider' as IslemTipi,
                    g.Aciklama,
                    g.Tutar,
                    g.Tarih,
                    'Giderler' as TabloAdi
                FROM Giderler g
                WHERE CAST(g.Tarih AS DATE) = @Tarih
                
                UNION ALL
                
                SELECT 
                    p.Id,
                    'SİSTEM' as UstaAd,
                    'POS Transfer' as IslemTipi,
                    p.Aciklama,
                    p.Tutar,
                    p.Tarih,
                    'PosTransfer' as TabloAdi
                FROM PosTransfer p
                WHERE CAST(p.Tarih AS DATE) = @Tarih
                
                ORDER BY Tarih DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // Toplam gelir - Tarih parametreli
    public decimal GetToplamGelir(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(SUM(Tutar),0) FROM Islemler WHERE CAST(Tarih AS DATE) = @Tarih", conn);
            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }

    // Toplam gider - Tarih parametreli
    public decimal GetToplamGider(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(SUM(Tutar),0) FROM Giderler WHERE CAST(Tarih AS DATE) = @Tarih", conn);
            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }

    // Patron kazancı - Tarih parametreli
    public decimal GetPatronKazanci(DateTime tarih)
    {
        decimal patronKazanci = 0;

        using (var conn = GetConnection())
        {
            conn.Open();

            // Patronun kendi işlemleri
            SqlCommand cmdPatron = new SqlCommand(@"
                SELECT ISNULL(SUM(Tutar),0) FROM Islemler 
                WHERE UstaId IN (SELECT Id FROM Ustalar WHERE IsPatron = 1)
                AND CAST(Tarih AS DATE) = @Tarih", conn);
            cmdPatron.Parameters.AddWithValue("@Tarih", tarih.Date);
            patronKazanci += Convert.ToDecimal(cmdPatron.ExecuteScalar());

            // Çalışanların işlemlerinden %50
            SqlCommand cmdCalisan = new SqlCommand(@"
                SELECT ISNULL(SUM(Tutar)*0.5,0) FROM Islemler 
                WHERE UstaId IN (SELECT Id FROM Ustalar WHERE IsPatron = 0)
                AND CAST(Tarih AS DATE) = @Tarih", conn);
            cmdCalisan.Parameters.AddWithValue("@Tarih", tarih.Date);
            patronKazanci += Convert.ToDecimal(cmdCalisan.ExecuteScalar());
        }

        return patronKazanci;
    }

    // Çalışan kazancı - Tarih parametreli
    public decimal GetCalisanKazanci(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT ISNULL(SUM(Tutar)*0.5,0) FROM Islemler 
                WHERE UstaId IN (SELECT Id FROM Ustalar WHERE IsPatron = 0)
                AND CAST(Tarih AS DATE) = @Tarih", conn);
            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }

    // Kişisel kazanç raporu - Tarih parametreli
    public DataTable GetKisiselKazancRaporu(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            string query = @"
                SELECT 
                    u.Ad as UstaAd,
                    u.IsPatron,
                    CASE WHEN u.IsPatron = 1 THEN 'Patron' ELSE 'Çalışan' END as Rol,
                    ISNULL(SUM(i.Tutar), 0) as ToplamGelir,
                    CASE 
                        WHEN u.IsPatron = 1 THEN ISNULL(SUM(i.Tutar), 0) -- Patron %100 alır
                        ELSE ISNULL(SUM(i.Tutar) * 0.5, 0) -- Çalışan %50 alır
                    END as NetKazanc
                FROM Ustalar u
                LEFT JOIN Islemler i ON u.Id = i.UstaId AND CAST(i.Tarih AS DATE) = @Tarih
                GROUP BY u.Id, u.Ad, u.IsPatron
                ORDER BY u.IsPatron DESC, u.Ad";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // POS Transfer - Tarih parametreli
    public decimal GetPosTransfer(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(SUM(Tutar),0) FROM PosTransfer WHERE CAST(Tarih AS DATE) = @Tarih", conn);
            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }

    // Önceki kasa bakiyesi - Tarih parametreli
    public decimal GetOncekiKasa(DateTime tarih)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT TOP 1 ISNULL(KapanisKasa,0) 
                FROM KasaHareketleri 
                WHERE Tarih < @Tarih
                ORDER BY Tarih DESC, Id DESC", conn);

            cmd.Parameters.AddWithValue("@Tarih", tarih.Date);

            object result = cmd.ExecuteScalar();
            return result != DBNull.Value && result != null ? Convert.ToDecimal(result) : 0;
        }
    }

    // POS ekleme (düzeltilmiş)
    public void AddPos(decimal tutar, string aciklama)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                // 1. POS tablosuna kaydet
                SqlCommand cmd1 = new SqlCommand(
                    "INSERT INTO PosTransfer (Tutar, Aciklama, Tarih) VALUES (@Tutar, @Aciklama, GETDATE())", conn, tran);
                cmd1.Parameters.AddWithValue("@Tutar", tutar);
                cmd1.Parameters.AddWithValue("@Aciklama", aciklama);
                cmd1.ExecuteNonQuery();

                // 2. Günlük toplam değerleri hesapla
                decimal toplamGelir = 0;
                SqlCommand cmd2 = new SqlCommand(
                    "SELECT ISNULL(SUM(Tutar),0) FROM Islemler WHERE CAST(Tarih AS DATE) = CAST(GETDATE() AS DATE)", conn, tran);
                toplamGelir = Convert.ToDecimal(cmd2.ExecuteScalar());

                decimal toplamGider = 0;
                SqlCommand cmd3 = new SqlCommand(
                    "SELECT ISNULL(SUM(Tutar),0) FROM Giderler WHERE CAST(Tarih AS DATE) = CAST(GETDATE() AS DATE)", conn, tran);
                toplamGider = Convert.ToDecimal(cmd3.ExecuteScalar());

                decimal gunlukPosTransfer = 0;
                SqlCommand cmd4 = new SqlCommand(
                    "SELECT ISNULL(SUM(Tutar),0) FROM PosTransfer WHERE CAST(Tarih AS DATE) = CAST(GETDATE() AS DATE)", conn, tran);
                gunlukPosTransfer = Convert.ToDecimal(cmd4.ExecuteScalar());

                // 3. Önceki kasa getir
                decimal oncekiKasa = GetOncekiKasa(DateTime.Today); // örnek olarak bugünün tarihi


                // 4. Yeni kasa hesapla
                decimal yeniKapanis = oncekiKasa + toplamGelir - toplamGider - gunlukPosTransfer;

                // 5. Kasa hareketlerini güncelle (bugünkü kayıt var mı kontrol et)
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM KasaHareketleri WHERE Tarih = CAST(GETDATE() AS DATE)", conn, tran);
                int kayitSayisi = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (kayitSayisi > 0)
                {
                    // Güncelle
                    SqlCommand updateCmd = new SqlCommand(@"
                        UPDATE KasaHareketleri 
                        SET ToplamGelir = @ToplamGelir,
                            ToplamGider = @ToplamGider,
                            PosTransfer = @PosTransfer,
                            KapanisKasa = @KapanisKasa
                        WHERE Tarih = CAST(GETDATE() AS DATE)", conn, tran);
                    updateCmd.Parameters.AddWithValue("@ToplamGelir", toplamGelir);
                    updateCmd.Parameters.AddWithValue("@ToplamGider", toplamGider);
                    updateCmd.Parameters.AddWithValue("@PosTransfer", gunlukPosTransfer);
                    updateCmd.Parameters.AddWithValue("@KapanisKasa", yeniKapanis);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    // Yeni kayıt ekle
                    SqlCommand insertCmd = new SqlCommand(@"
                        INSERT INTO KasaHareketleri (Tarih, OncekiKasa, ToplamGelir, ToplamGider, PosTransfer, KapanisKasa) 
                        VALUES (CAST(GETDATE() AS DATE), @OncekiKasa, @ToplamGelir, @ToplamGider, @PosTransfer, @KapanisKasa)", conn, tran);
                    insertCmd.Parameters.AddWithValue("@OncekiKasa", oncekiKasa);
                    insertCmd.Parameters.AddWithValue("@ToplamGelir", toplamGelir);
                    insertCmd.Parameters.AddWithValue("@ToplamGider", toplamGider);
                    insertCmd.Parameters.AddWithValue("@PosTransfer", gunlukPosTransfer);
                    insertCmd.Parameters.AddWithValue("@KapanisKasa", yeniKapanis);
                    insertCmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }

    // Veritabanı tabloları oluşturma
    public void CreateTablesIfNotExists()
    {
        using (var conn = GetConnection())
        {
            conn.Open();

            // Silinmiş işlemler audit tablosu
            string createAuditTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SilinmisIslemler' AND xtype='U')
                CREATE TABLE SilinmisIslemler (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    OriginalIslemId INT NOT NULL,
                    Aciklama NVARCHAR(200),
                    Tutar DECIMAL(10,2) NOT NULL,
                    SilenKisi NVARCHAR(100) NOT NULL,
                    SilmeTarihi DATETIME DEFAULT GETDATE()
                )";

            SqlCommand cmd = new SqlCommand(createAuditTable, conn);
            cmd.ExecuteNonQuery();
        }
    }
}