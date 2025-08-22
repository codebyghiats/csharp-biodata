using System;
class Biodata{

    public string Nama ="";
    public string Alamat = "";
    public string JenisKelamin = "";
    public int Umur;
    public int Notelp;

    public void ubahdata(string nama, string alamat, string jenisKelamin, int umur, int notelp){
        this.Nama = nama;
        this.Alamat = alamat;
        this.JenisKelamin = jenisKelamin;
        this.Umur = umur;
        this.Notelp = notelp;
        Console.WriteLine($"Nama: {this.Nama}");
        Console.WriteLine($"Alamat: {this.Alamat}");
        Console.WriteLine($"Jenis Kelamin: {this.JenisKelamin}");
        Console.WriteLine($"Umur: {this.Umur}");
        Console.WriteLine($"No Telepon: {this.Notelp}");
    }
    
}
class Program{
    static void Main(string[] args){
        Biodata biodata = new Biodata();
        // Input dataa
        Console.WriteLine("=== Ubah Data Biodata ===");
        Console.WriteLine("Masukkan data baru:");
        Console.Write("Nama: ");
        biodata.Nama = Console.ReadLine();
        Console.Write("Alamat: ");
        biodata.Alamat = Console.ReadLine();
        Console.Write("Jenis Kelamin: ");
        biodata.JenisKelamin = Console.ReadLine();
        Console.Write("Umur: ");
        biodata.Umur = int.Parse(Console.ReadLine());
        Console.Write("No Telepon: ");
        biodata.Notelp = int.Parse(Console.ReadLine());
        biodata.ubahdata(biodata.Nama, biodata.Alamat, biodata.JenisKelamin, biodata.Umur, biodata.Notelp);
        
        // Tampilkan data biodata
        Console.WriteLine("\n======== Data Biodata ========");
        Console.WriteLine("Data Biodata yang telah diubah");
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Nama: {biodata.Nama}"); 
        Console.WriteLine($"Alamat: {biodata.Alamat}");
        Console.WriteLine($"Jenis Kelamin: {biodata.JenisKelamin}");
        Console.WriteLine($"Umur: {biodata.Umur}");
        Console.WriteLine($"No Telepon: {biodata.Notelp}");
    }
}
