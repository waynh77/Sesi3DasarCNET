

using Sesi3DasarCNET;

namespace contoh1
{
    class Program
    {
        static void Main(string[] args)
        {
            double nilaiAkhir=80.5;
            int kehadiran = 90;

            //Console.Write("Nilai Akhir: ");
            //nilaiAkhir = Convert.ToDouble(Console.ReadLine());

            if (kehadiran < 75)
            {
                Console.WriteLine("Tidak lulus: kehadiran kurang.");
            }
            else
            {
                if (nilaiAkhir >= 85)
                {
                    Console.WriteLine("Predikat: Sangat Memuaskan");
                }
                else if (nilaiAkhir >= 70)
                {
                    Console.WriteLine("Predikat: Memuaskan");
                }
                else
                {
                    Console.WriteLine("Perlu mengikuti ujian perbaikan.");
                }

                // Ternary operator ringkas
                string status = nilaiAkhir >= 70 ? "LULUS" : "REMIDI";

                Console.WriteLine($"Status: {status}");
            }

            char grade = 'B';
            string keterangan;

            switch (grade)
            {
                case 'A':
                    keterangan = "Istimewa";
                    break;
                case 'B':
                    keterangan = "Baik";
                    break;
                case 'C':
                    keterangan = "Cukup";
                    break;
                default:
                    keterangan = "Tidak Valid";
                    break;
            }
            Console.WriteLine($"Grade {grade} : {keterangan}");

            char grade2 = 'A';

            // Langsung mengembalikan nilai (expression)
            string keterangan2 = grade2 switch
            {
                'A' => "Istimewa",
                'B' => "Baik",
                'C' => "Cukup",
                'D' => "Kurang",
                'E' => "Gagal",
                _ => "Grade Tidak Valid" // discard pattern
            };
            Console.WriteLine($"Grade2 {grade2} : {keterangan2}");

            // Console.WriteLine($"Hasil: {keterangan2}"); 

            // Type pattern & logical 'is not null'
            object input = 92.5;
            if (input is double nilai && nilai is >= 85)
            {
                Console.WriteLine($"Nilai valid kategori A: {nilai}");
            }
            if (input is not null)
            {
                Console.WriteLine("Data tersedia.");
            }
            //double skor = 78.5;
            string grade3 =konversi.KonversiGrade(nilaiAkhir);
            Console.WriteLine($"Grade3 {nilaiAkhir} : {grade3}");

            string[] mhs = ["Andi", "Budi", "Citra"];

            // Cocok saat membutuhkan nomor indeks
            // atau memodifikasi elemen array
            for (int i = 0; i < mhs.Length; i++)
            {
                if(i==1)
                {
                    continue;
                }
                Console.WriteLine($"{i + 1}. {mhs[i]}");
            }

            // Iterasi mundur (decrement)
            for (int i = mhs.Length - 1; i >= 0; i--)
            {
                Console.WriteLine($"Mundur: {mhs[i]}");
            }

            foreach (string nama in mhs)
            {
                Console.WriteLine($"Nama: {nama}");
            }

            int[] daftarNilai = [80, 90, 75, 88];
            int total = 0;

            // Lebih bersih & bebas risiko IndexOutOfRange
            // Variabel iterasi bersifat read-only
            foreach (int nilaix in daftarNilai)
            {
                total += nilaix;
                Console.WriteLine($"Memproses: {nilaix}");
            }

            double rata = (double)total / daftarNilai.Length;
            Console.WriteLine($"Rata-rata: {rata:F2}");

            int percobaan = 3;
            int maxCoba = 3;

            while (percobaan < maxCoba)
            {
                percobaan++;
                Console.WriteLine($"Percobaan ke-{percobaan}");
            }
            double inputNilai;
            do
            {
                Console.Write("Masukkan nilai (0-100): ");
                inputNilai = double.Parse(Console.ReadLine()!);
                if (inputNilai > 100)
                {
                    break;
                }
            }
            while (inputNilai < 0 || inputNilai > 100);

            Console.WriteLine($"Nilai diterima: {inputNilai}");

            int[] skorUjian = [85, -1, 90, 100, 70];

            foreach (int skor in skorUjian)
            {
                // Abaikan data tidak valid (-1)
                if (skor < 0)
                {
                    Console.WriteLine("Data rusak dilewati...");
                    continue;
                }

                Console.WriteLine($"Memeriksa skor: {skor}");

                // Hentikan pencarian jika menemukan nilai sempurna
                if (skor == 100)
                {
                    Console.WriteLine("Nilai sempurna ditemukan! Stop.");
                    break;
                }
            }

            // 1. Alokasi ukuran tetap (default value = 0)
            int[] nilai1 = new int[4];
            nilai1[0] = 80;
            nilai1[1] = 92;
            foreach (int n in nilai1)
            {
                Console.WriteLine($"Nilai: {n}");
            }

            // 2. Inisialisasi langsung (Klasik)
            string[] matkul = { "Algoritma", "PBO", "Basis Data" };
            foreach (string m in matkul)
            {
                Console.WriteLine($"Mata kuliah: {m}");
            }

            // 3. Collection Expression (Modern .NET / C# 12+)
            double[] ipk = [3.75, 3.90, 3.40, 3.85];
            double ipkAkhir = ipk[^1]; // Akses elemen terakhir (Index from end ^)

            // Akses elemen pertama & terakhir (Index from end ^)
            Console.WriteLine($"Pertama : {ipk[0]}");
            Console.WriteLine($"Terakhir: {ipk[^1]}");
            Console.WriteLine($"Jumlah  : {ipk.Length}");

            int[] angka = [78, 95, 64, 88, 91];
            Console.WriteLine($"Data Asli: {string.Join(", ", angka)}");

            // 1. Pengurutan (Ascending) & Pembalikan
            Array.Sort(angka);    // [64, 78, 88, 91, 95]
            Console.WriteLine($"Data Urut: {string.Join(", ", angka)}");

            Array.Reverse(angka); // [95, 91, 88, 78, 64]
            Console.WriteLine($"Data Terbalik: {string.Join(", ", angka)}");

            // 2. Pencarian indeks elemen
            int posisi = Array.IndexOf(angka, 88); // indeks 2
            Console.WriteLine($"Posisi 88: {posisi}");

            // 3. Menyalin array
            int[] salinan = new int[angka.Length];
            Array.Copy(angka, salinan, angka.Length);
            Console.WriteLine($"Data Salinan: {string.Join(", ", salinan)}");

            // 4. Agregasi cepat via System.Linq
            double rata1 = angka.Average();
            Console.WriteLine($"Rata-rata: {rata1:F2}");
            int maks = angka.Max();
            Console.WriteLine($"Maksimum: {maks}");
            int min = angka.Min();
            Console.WriteLine($"Minimum: {min}");



        }



        

    }
}
