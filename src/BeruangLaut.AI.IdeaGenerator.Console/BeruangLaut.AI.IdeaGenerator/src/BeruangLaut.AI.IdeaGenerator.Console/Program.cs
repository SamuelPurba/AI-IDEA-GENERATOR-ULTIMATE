using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace BeruangLaut.ID
{
    class Program
    {
        // Database ide bisnis yang lebih kaya
        static readonly Dictionary<int, (string Nama, string[] Prefix, string[] Suffix)> KategoriDB = new()
        {
            { 1, ("Kuliner & F&B",
                  new[] { "Kopi", "Mie", "Rice Bowl", "Dessert Box", "Boba", "Camilan", "Frozen Food", "Sambal", "Roti", "Jus", "Ayam Geprek", "Martabak" },
                  new[] { "Nusantara", "Homemade", "Premium", "Viral", "Sehat", "Kekinian", "Go", "Express", "Lokal", "Artisan", "Sultan", "Mantul" })
            },
            { 2, ("Fashion & Kecantikan",
                  new[] { "Kaos", "Hijab", "Scarf", "Tas", "Sepatu", "Skincare", "Makeup", "Aksesoris", "Outer", "Celana", "Kemeja", "Dress" },
                  new[] { "Ethnic", "Modern", "Sustainable", "Print", "Limited", "Daily", "Lokal", "Branded", "Custom", "Vintage", "Eco", "Signature" })
            },
            { 3, ("Ekspor Komoditas",
                  new[] { "Kopi Arabika", "Kopi Robusta", "Rempah", "Kelapa", "Rumput Laut", "Sarung Tangan Golf", "Furnitur Rotan", "Arang Briket", "Teh", "Kakao", "Vanili", "Pala" },
                  new[] { "Organik", "Grade A", "Premium", "Export Quality", "Nusantara", "Global", "Trade", "Harvest", "Origin", "Specialty", "Prime", "Selection" })
            },
            { 4, ("Jasa Digital",
                  new[] { "Web Development", "SEO", "Social Media", "Content Creator", "Ads", "Video Editing", "UI/UX", "Copywriting", "Branding", "Konsultan IT", "AI Integration", "Chatbot" },
                  new[] { "Pro", "Expert", "Agency", "Studio", "Lab", "Hub", "Solutions", "Creative", "Fast", "Scale", "Genius", "Booster" })
            }
        };

        static readonly Random Rand = new();

        static void Main(string[] args)
        {
            // Setup Encoding agar emoji dan karakter khusus tampil sempurna
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "🐻‍❄️ BeruangLaut.ID - AI Idea Generator Ultimate";

            // Tampilkan logo startup
            TampilkanSplashScreen();

            bool jalanLagi = true;
            while (jalanLagi)
            {
                Console.Clear();
                TampilkanHeader();

                // --- KUESIONER INTERAKTIF ---
                int kategori = TanyaInput("1. Pilih Kategori Bisnis", 1, 4,
                    "   [1] Kuliner / F&B\n   [2] Fashion & Kecantikan\n   [3] Ekspor Komoditas\n   [4] Jasa Digital / Teknologi");

                int target = TanyaInput("2. Target Pasar Utama", 1, 3,
                    "   [1] Lokal / Dalam Negeri\n   [2] Internasional (Ekspor)\n   [3] Campuran (Lokal + Ekspor)");

                int modal = TanyaInput("3. Estimasi Modal Awal", 1, 3,
                    "   [1] < Rp 10 Juta\n   [2] Rp 10 Juta - Rp 50 Juta\n   [3] > Rp 50 Juta");

                Console.Write("\n4. Nama Pemilik / Brand (Enter untuk default 'Khe'): ");
                string namaOwner = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(namaOwner))
                    namaOwner = "Khe";

                // --- PROSES AI (Efek Loading Canggih) ---
                TampilkanLoadingAI();

                // --- HASIL GENERATE ---
                string hasilIde = GenerateIdeAI(kategori, target, modal, namaOwner);

                Console.Clear();
                TampilkanHeader();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
                Console.WriteLine("║          💡 HASIL GENERATOR AI ULTIMATE 💡           ║");
                Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");
                Console.ResetColor();

                Console.WriteLine(hasilIde);

                // --- MENU PASCA GENERATE ---
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n───────────────────────────────────────────────────────");
                Console.ResetColor();

                // Simpan ke file
                Console.Write("💾 Simpan hasil ke file .txt? (y/n): ");
                if (Console.ReadLine()?.Trim().ToLower() == "y")
                {
                    SimpanKeFile(hasilIde);
                }

                // Opsi generate ulang
                Console.Write("\n🔄 Ingin generate ide lagi? (y/n): ");
                string lagi = Console.ReadLine()?.Trim().ToLower() ?? "n";
                jalanLagi = (lagi == "y" || lagi == "yes");
            }

            Console.WriteLine("\n👋 Terima kasih telah menggunakan BeruangLaut.ID AI Generator Ultimate.");
            Console.WriteLine("   Sampai jumpa lagi, Khe! Semoga sukses selalu.");
            Thread.Sleep(2000);
        }

        // ====================== FUNGSI UTAMA ======================
        static void TampilkanSplashScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
    ╔══════════════════════════════════════════════════════════════╗
    ║                                                              ║
    ║   ██████╗ ███████╗██████╗ ██╗   ██╗ █████╗ ███╗   ██╗ ██████╗ ║
    ║   ██╔══██╗██╔════╝██╔══██╗██║   ██║██╔══██╗████╗  ██║██╔════╝ ║
    ║   ██████╔╝█████╗  ██████╔╝██║   ██║███████║██╔██╗ ██║██║  ███╗║
    ║   ██╔══██╗██╔══╝  ██╔══██╗██║   ██║██╔══██║██║╚██╗██║██║   ██║║
    ║   ██████╔╝███████╗██║  ██║╚██████╔╝██║  ██║██║ ╚████║╚██████╔╝║
    ║   ╚═════╝ ╚══════╝╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝ ║
    ║                                                               ║
    ║            🐻‍❄️  AI IDEA GENERATOR ULTIMATE  🐻‍❄️  ║
    ║                      by BeruangLaut.ID                       ║
    ╚══════════════════════════════════════════════════════════════╝
            ");
            Console.ResetColor();
            Console.WriteLine("\n      Tekan tombol apa saja untuk memulai...");
            Console.ReadKey(true);
        }

        static void TampilkanHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║     🐻‍❄️  BERUANGLAUT.ID - AI IDEA GENERATOR PRO  🐻‍❄️     ║");
            Console.WriteLine("║            Platform Sederhana Bertenaga AI           ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝\n");
            Console.ResetColor();
        }

        static int TanyaInput(string judul, int min, int max, string opsiText)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n📋 {judul}:");
            Console.ResetColor();
            Console.WriteLine(opsiText);

            int pilihan = -1;
            while (pilihan < min || pilihan > max)
            {
                Console.Write("➡️  Masukkan nomor pilihan: ");
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out pilihan) || pilihan < min || pilihan > max)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"   ⚠️  Harap masukkan angka {min}-{max}!");
                    Console.ResetColor();
                }
            }
            return pilihan;
        }

        static void TampilkanLoadingAI()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n⚡ AI sedang memproses data dan meramu ide terbaik...");
            Console.ResetColor();

            string[] spinner = { "🧠 ", "💭 ", "✨ ", "⚙️ ", "🔍 ", "📊 " };
            Console.Write("   ");
            for (int i = 0; i < 15; i++)
            {
                Console.Write(spinner[i % spinner.Length]);
                Thread.Sleep(200);
                // Hapus karakter sebelumnya (backspace)
                if (i < 14) Console.Write("\b \b");
            }
            Console.WriteLine("\n");
        }

        static string GenerateIdeAI(int kat, int target, int modal, string owner)
        {
            var dataKat = KategoriDB[kat];
            string kategoriNama = dataKat.Nama;
            string[] prefixList = dataKat.Prefix;
            string[] suffixList = dataKat.Suffix;

            string prefix = prefixList[Rand.Next(prefixList.Length)];
            string suffix = suffixList[Rand.Next(suffixList.Length)];
            string namaIde = $"{prefix} {suffix}";

            // Tambahkan variasi penulisan ide
            string variasi = Rand.Next(3) switch
            {
                0 => $"'{namaIde}'",
                1 => $"“{namaIde}”",
                _ => $"{namaIde}"
            };

            string targetStr = target switch
            {
                1 => "🇮🇩 Fokus Pasar Domestik",
                2 => "🌍 Fokus Ekspor (Internasional)",
                3 => "🌐 Hybrid (Lokal + Ekspor)",
                _ => "🎯 Pasar Umum"
            };

            string strategi = modal switch
            {
                1 => "💸 Bootstrapping: Mulai dari rumah, maksimalkan konten organik (TikTok/IG), sistem pre-order.",
                2 => "💰 Scale-Up: Investasi branding premium, booth bazar, kolaborasi influencer mikro.",
                3 => "🏦 Ekspansi: Buka gerai/office sendiri, sasar B2B/ekspor, ikut pameran dagang.",
                _ => "📊 Sesuaikan strategi dengan kondisi pasar."
            };

            string namaBersih = namaIde.Replace(" ", "").Replace("'", "").Replace("“", "").Replace("”", "").ToLower();
            string username = $"@{namaBersih}_{owner[..Math.Min(3, owner.Length)].ToLower()}";

            // Analisis singkat (dinamis)
            string peluang = (kat == 3) ? "Permintaan ekspor tinggi, margin besar, pasar global." :
                             (kat == 4) ? "Pasar digital terus berkembang, recurring income potensial." :
                             "Pasar luas, kebutuhan dasar, mudah dijalankan.";

            string tantangan = (modal == 1) ? "Promosi terbatas, perlu konsistensi konten organik." :
                               (target == 2) ? "Perlu pemahaman regulasi ekspor dan logistik." :
                               "Persaingan ketat, butuh diferensiasi dan branding kuat.";

            // Quick win tips
            string quickWin = kat switch
            {
                1 => "Coba buat 3 konten video pendek masak/makan dan lihat respon pasar.",
                2 => "Buat katalog digital di Canva dan tawarkan ke 10 teman dekat.",
                3 => "Cari 3 buyer potensial di LinkedIn atau platform B2B (Alibaba, TradeIndia).",
                4 => "Buat portofolio 1 sample project dan tawarkan gratis ke 1 UMKM.",
                _ => "Riset 3 kompetitor sukses dan tiru strategi kontennya."
            };

            StringBuilder sb = new();
            sb.AppendLine($"👤 Pemilik Ide   : {char.ToUpper(owner[0]) + owner[1..]}");
            sb.AppendLine($"📦 Kategori      : {kategoriNama}");
            sb.AppendLine($"🎯 Target Pasar  : {targetStr}");
            sb.AppendLine($"💰 Kategori Modal: {(modal == 1 ? "Mikro (<10jt)" : modal == 2 ? "Menengah (10-50jt)" : "Besar (>50jt)")}");
            sb.AppendLine();
            sb.AppendLine($"✨ IDE UTAMA     : {variasi}");
            sb.AppendLine();
            sb.AppendLine("📈 ANALISIS AI SINGKAT:");
            sb.AppendLine($"   • Peluang    : {peluang}");
            sb.AppendLine($"   • Tantangan  : {tantangan}");
            sb.AppendLine();
            sb.AppendLine("🎯 SARAN STRATEGI AI:");
            sb.AppendLine($"   {strategi}");
            sb.AppendLine($"   🔥 Quick Win : {quickWin}");
            sb.AppendLine();
            sb.AppendLine("🏷️  REKOMENDASI NAMA DOMAIN / USERNAME:");
            sb.AppendLine($"   🌐 {namaBersih}.com / {username}");

            return sb.ToString();
        }

        static void SimpanKeFile(string konten)
        {
            string namaFile = "Idea_Output.txt";
            try
            {
                string dataTersimpan = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n{konten}\n{new string('-', 50)}\n\n";
                File.AppendAllText(namaFile, dataTersimpan, Encoding.UTF8);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✅ Hasil berhasil disimpan ke file '{namaFile}'.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Gagal menyimpan file: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}