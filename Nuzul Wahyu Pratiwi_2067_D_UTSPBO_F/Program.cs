using System;
using System.Numerics;
using utspbo;
namespace utspbo
{
    public class PinjamBuku
    {
        private string namaAnggota { get; set; }
        private int idAnggota { set; get; }
        private string judulBuku { get; set; }

        class Pinjambuku(string namaAnggota, int idAnggota, string judulBuku);

        public virtual void tampilInfo()
        {
            Console.WriteLine($"Anggota: {namaAnggota} | ID: {idAnggota} | Buku: {judulBuku}");
        }
        abstract virtual void hitungBiayaPinjam()
        {
           
        }

    }

    public class BukuReguler : PinjamBuku
    {
        public double biayaPerHari;
        class Bukureguler(string namaAnggota, int idAnggota, string judulBuku, double biayaPerhari) : base (namaAnggota, idAnggota, biayaPerHari)

        public override void tampilInfo()
        {
            base.tampilInfo();
            Console.WriteLine($"Total biaya: {biayaPerHari}");

        }
    }


    public class BukuReferensi : PinjamBuku
    {
        public double biayaPerHari;
        public double biayaAsuransi;

        class Bukureferensi(string namaAnggota, int idAnggota, string judulBuku, double biayaPerhari, double biayaAsuransi):base (namaAnggota, idAnggota, biayaPerHari)

        public override void tampilInfo()
        {
           base.tampilInfo();
           Console.WriteLine($"Total biaya : {biayaPerHari + biayaAsuransi}");
        }
        

        
    }
}

public class RiwayatPinjam
{

}
class program
{
    static void Main
    {
        PinjamBuku p = new PinjamBuku("Tiwi", A102,"Ensiklopedia");


    }
}