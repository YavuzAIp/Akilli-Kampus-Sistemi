using System;
using System.Collections.Generic;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using ApplicationLayer.Observer;
using ApplicationLayer.Factory;
using InfrastructureLayer.Factories;
using ApplicationLayer.Singleton;

namespace PresentationLayer
{
    class Program
    {
        // Sistem verilerini hafızada tutacağımız koleksiyonlar (Basit Veri Yönetimi)
        static List<IUser> kullanicilar = new List<IUser>();
        static Dictionary<IUser, string> bildirimTercihleri = new Dictionary<IUser, string>();
        static List<IAnnouncement> gecmisDuyurular = new List<IAnnouncement>();

        // Publisher (Duyuru Yayıncı) nesnemiz sistem açık kaldıkça yaşayacak
        static AnnouncementPublisher publisher = new AnnouncementPublisher();

        static void Main(string[] args)
        {
            bool dongu = true;
            while (dongu)
            {
                Console.Clear(); // Her menüye dönüşte ekranı temizler, şık durur
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("==================================================");
                Console.WriteLine("   AKILLI KAMPÜS ETKİLEŞİMLİ YÖNETİM PANELİ");
                Console.WriteLine("==================================================\n");
                Console.ResetColor();

                Console.WriteLine("[1] Sisteme Yeni Kullanıcı Ekle (Adım 1 ve 2)");
                Console.WriteLine("[2] Kayıtlı Kullanıcıları Listele");
                Console.WriteLine("[3] Yeni Duyuru Yayınla (Adım 3, 4, 5, 6, 7, 8)");
                Console.WriteLine("[4] Geçmiş Duyuruları Görüntüle");
                Console.WriteLine("[0] Çıkış\n");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": KullaniciEkle(); break;
                    case "2": KullanicilariListele(); break;
                    case "3": DuyuruYayinla(); break;
                    case "4": GecmisDuyurulariGoster(); break;
                    case "0": dongu = false; break;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        Bekle();
                        break;
                }
            }
        }

        // --- ADIM 1 ve 2: Kullanıcı Ekleme ve Tercih Belirleme ---
        static void KullaniciEkle()
        {
            Console.WriteLine("\n--- YENİ KULLANICI EKLE ---");
            Console.Write("Ad Soyad: ");
            string ad = Console.ReadLine() ?? "Bilinmeyen";

            Console.Write("Rol Seçin (1: Öğrenci, 2: Öğretmen): ");
            string rolSecim = Console.ReadLine() ?? "1";

            IUser yeniKullanici;
            if (rolSecim == "2") yeniKullanici = new Teacher(ad);
            else yeniKullanici = new Student(ad);

            Console.Write("Bildirim Tercihi (1: SMS, 2: E-Posta): ");
            string tercihSecim = Console.ReadLine() ?? "1";
            string tercih = tercihSecim == "2" ? "email" : "sms";

            // Sisteme kayıt işlemleri
            kullanicilar.Add(yeniKullanici);
            bildirimTercihleri.Add(yeniKullanici, tercih);
            publisher.Attach(yeniKullanici); // Kullanıcıyı Observer listesine ekle

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[BAŞARILI] {ad} ({yeniKullanici.Role}) sisteme eklendi. {tercih.ToUpper()} tercih edildi.");
            Console.ResetColor();
            Bekle();
        }

        // --- EKSTRA: Kullanıcıları Listeleme ---
        static void KullanicilariListele()
        {
            Console.WriteLine("\n--- KAYITLI KULLANICILAR ---");
            if (kullanicilar.Count == 0) Console.WriteLine("Sistemde henüz kayıtlı kullanıcı yok.");

            foreach (var user in kullanicilar)
            {
                string tercih = bildirimTercihleri.ContainsKey(user) ? bildirimTercihleri[user] : "Belirsiz";
                Console.WriteLine($"- {user.Name} | Rol: {user.Role} | Bildirim Kanalı: {tercih.ToUpper()}");
            }
            Bekle();
        }

        // --- ADIM 3, 4, 5, 6, 7, 8: Duyuru Akışı ---
        static void DuyuruYayinla()
        {
            Console.WriteLine("\n--- YENİ DUYURU YAYINLA ---");
            if (kullanicilar.Count == 0)
            {
                Console.WriteLine("Önce sisteme kullanıcı eklemelisiniz!");
                Bekle();
                return;
            }

            // 3. Yönetici yeni bir sınav duyurusu oluşturur
            Console.Write("Tür (1: Sınav, 2: Etkinlik): ");
            string turSecim = Console.ReadLine() ?? "1";
            string tur = turSecim == "2" ? "etkinlik" : "sınav";

            Console.Write("Başlık: ");
            string baslik = Console.ReadLine() ?? "Başlıksız";

            Console.Write("İçerik: ");
            string icerik = Console.ReadLine() ?? "İçerik yok";

            // 4. Factory uygun duyuru nesnesini üretir
            var duyuru = AnnouncementFactory.CreateAnnouncement(tur, baslik, icerik);
            gecmisDuyurular.Add(duyuru); // Basit veri yönetimi: Geçmişe ekle

            // 5 ve 6. Duyuru yayınlanır ve Observer yapısı ile uyarılır
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n>>> OBSERVER TETİKLENİYOR (Genel Duyuru) <<<");
            Console.ResetColor();
            publisher.Notify(duyuru);

            // 7 ve 8. Singleton ve NotificationFactory ile kişisel bildirimler konsolda gösterilir
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n>>> BİLDİRİM MERKEZİ SINGLETON DAĞITIMI (Kişisel Akış) <<<");
            Console.ResetColor();
            var notificationCenter = NotificationCenter.Instance;

            foreach (var user in kullanicilar)
            {
                // Kullanıcının tercih ettiği bildirim kanalını al
                if (bildirimTercihleri.TryGetValue(user, out string tercih))
                {
                    // Factory uygun bildirim kanalını üretir
                    var bildirimKanali = NotificationFactory.CreateNotification(tercih);
                    notificationCenter.RouteNotification(duyuru.Title, user, bildirimKanali);
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[BAŞARILI] Duyuru tüm kullanıcılara tercih ettikleri kanallar üzerinden iletildi!");
            Console.ResetColor();
            Bekle();
        }

        // --- EKSTRA: Geçmiş Duyuruları Listeleme ---
        static void GecmisDuyurulariGoster()
        {
            Console.WriteLine("\n--- GEÇMİŞ DUYURULAR ---");
            if (gecmisDuyurular.Count == 0) Console.WriteLine("Henüz yayınlanmış bir duyuru yok.");

            foreach (var d in gecmisDuyurular)
            {
                Console.WriteLine($"[{d.GetAnnouncementType()}] {d.Title} - {d.Content}");
            }
            Bekle();
        }

        // --- YARDIMCI METOT ---
        static void Bekle()
        {
            Console.WriteLine("\nDevam etmek için ENTER'a basın...");
            Console.ReadLine();
        }
    }
}