using System.Numerics;
using System.Security.Cryptography.X509Certificates;
namespace UTS_PBO_1049
{
    public abstract class PesananTransportasi
    {
        private string namaPenumpang;
        private string idPesanan;
        private string lokasiTujuan;

        public PesananTransportasi(string namaPenumpang, string idPesanan, string lokasiTujuan)
        {
            this.namaPenumpang = namaPenumpang;
            this.idPesanan = idPesanan;
            this.lokasiTujuan = lokasiTujuan;
        }
        public string NamaPenumpang
        {
            get { return namaPenumpang; }
            set { namaPenumpang = value; }
        }
        public string IDPesanan
        {
            get { return idPesanan; }
            set { idPesanan = value; }
        }
        public string LokasiTujuan
        {
            get { return LokasiTujuan; }
            set { LokasiTujuan = value; }
        }

        public virtual void tampilInfo()
        {
            Console.WriteLine($"Nama: {namaPenumpang}");
            Console.WriteLine($"ID: {idPesanan}");
            Console.WriteLine($"Tujuan: {lokasiTujuan}");
        }
        public abstract double hitungTarif(int jarakKm);
    }

    class LayananMotor : PesananTransportasi
    {
        private double tarifPerKm;

        public LayananMotor(string namaPenumpang, string idPesanan, string lokasiTujuan, double tarifPerKm) : base(namaPenumpang, idPesanan, lokasiTujuan)
        {
            this.tarifPerKm = tarifPerKm;
        }


        public override double hitungTarif(int jarakKm)
        {
            return jarakKm * tarifPerKm;
        }
    }

    class LayananMobil : PesananTransportasi
    {
        private double tarifPerKm;
        private double biayaTol;

        public LayananMobil(string namaPenumpang, string idPesanan, string lokasiTujuan, double tarifPerKm, double biayaTol) : base(namaPenumpang, idPesanan, lokasiTujuan)
        {
            this.tarifPerKm = tarifPerKm;

        }


        public override double hitungTarif(int jarakKm)
        {
            return jarakKm * tarifPerKm + biayaTol;
        }
    }

    public class RiwayatPerjalanan
    {
        private List<string> daftarperjalanan = new List<string>();
        public void tambahPerjalanan(string jenisLayanan, int jarakKm, string tanggalPesan) => daftarperjalanan.AddRange(jenisLayanan, jarakKm, tanggalPesan);

        public void cetakRiwayat()
        {
            Console.WriteLine("\nRiwayat Perjalanan:");

            for (int i = 0; i < daftarperjalanan.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + daftarperjalanan[i]);
            }
        }
    }

    // MAIN CLASS
    class Program
    {
        static void Main(string[] args)
        {
            // Objek Mobil
            PesananTransportasi pesanan = new LayananMobil("Budi", "TRX01", "Stasiun", 6500,100);
            pesanan.tampilInfo();

            double total = pesanan.hitungTarif(10);

            Console.WriteLine("Total: Rp " + total);

            // Composition
            RiwayatPerjalanan riwayat = new RiwayatPerjalanan();

            riwayat.tambahPerjalanan("Mobil", 10,"10-10-2025");

            riwayat.cetakRiwayat();


        }
    }

}