using System;
using System.Numerics;
using System.Runtime.CompilerServices;

abstract class PesananTransportasi()
{
    
        private string namaPenumpang { get; set; }
        private string idPenumpang { get; set; }
        private string lokasiTujuan { get; set; }

     private void Pesanan(string namapenumpang, string idpenumpang, string lokasitujuan)
    {
        namaPenumpang = namapenumpang;
        idPenumpang = idpenumpang;
        lokasiTujuan = lokasitujuan;

    }


    public virtual void tampilInfo()
    {
        Console.WriteLine("Nama: " {namapenumpang} | "ID: " {idpenumpang} | "Tujuan: " { lokasitujuan}  );
    }

   public virtual void hitungTarif()
    {
        Console.WriteLine("Layanan Motor");
        Total = jarakKm * tarifperkm;

        Console.WriteLine("Layanan Mobil");
        Total = (jarakKm * tarifperkm) + biayatol;
        
       
      
    } 
   
}

class LayananMotor (string Tarif) : PesananTransportasi
{
  
    private void Motor(int tarifperkm) : base  (string namapenumpang, string idpenumpang, string lokasitujuan)
    {
        Tarif = tarifperkm; 
        
    }

    public override void hitungTarif()
    {
        base.hitungTarif();
    }
}

class LayananMobil () : PesananTransportasi
{
    string Tarif {  get; set; }
    string Biayatol {  get; set; }
    private void Mobil(int tarifperkm, int biayaTol) : base (string namapenumpang, string idpenumpang, string lokasitujuan)
    {
        Tarif = tarifperkm;
        Biayatol = biayaTol;
    }

    public override void hitungTarif()
    {
        base.hitungTarif();
    }
}

class RiwayatPerjalanan(string layanan, int jarak)
{
    Layanan = layanan;
    Jarak = jarak;

    void tambahPerjalanan()
    {

    }

    void cetakRiwayat()
    {

    }
}

class Program
{
    
}