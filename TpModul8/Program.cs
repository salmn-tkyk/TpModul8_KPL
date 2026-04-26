using System;

class Program
{
    static void Main(string[] args)
    {
        CovidConfig config = new CovidConfig();

        config.UbahSatuan();

        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.data.satuan_suhu}: ");
        double suhuInput = Convert.ToDouble(Console.ReadLine());

        Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
        int hariDemamInput = Convert.ToInt32(Console.ReadLine());

        bool kondisiSuhu = false;
        if (config.data.satuan_suhu == "celcius")
        {
            kondisiSuhu = (suhuInput >= 36.5 && suhuInput <= 37.5);
        }
        else if (config.data.satuan_suhu == "fahrenheit")
        {
            kondisiSuhu = (suhuInput >= 97.7 && suhuInput <= 99.5);
        }

        bool kondisiHari = hariDemamInput < config.data.batas_hari_demam;

        if (kondisiSuhu && kondisiHari)
        {
            Console.WriteLine(config.data.pesan_diterima);
        }
        else
        {
            Console.WriteLine(config.data.pesan_ditolak);
        }
    }
}