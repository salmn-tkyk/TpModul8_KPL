using System;
using System.IO;
using System.Text.Json;

public class ConfigData
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }
}

public class CovidConfig
{
    // Variabel untuk menyimpan data konfigurasi
    public ConfigData data;
    private const string filePath = "covid_config.json";

    public CovidConfig()
    {
        if (!File.Exists(filePath))
        {
            data = new ConfigData
            {
                satuan_suhu = "celcius", // CONFIG1
                batas_hari_demam = 14,   // CONFIG2
                pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini", // CONFIG3
                pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini" // CONFIG4
            };
            SimpanKonfigurasi();
        }
        else
        {
            LoadKonfigurasi();
        }
    }

    public void LoadKonfigurasi()
    {
        string jsonString = File.ReadAllText(filePath);
        data = JsonSerializer.Deserialize<ConfigData>(jsonString);
    }

    public void SimpanKonfigurasi()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(data, options);
        File.WriteAllText(filePath, jsonString);
    }

    public void UbahSatuan()
    {
        data.satuan_suhu = (data.satuan_suhu == "celcius") ? "fahrenheit" : "celcius";
        SimpanKonfigurasi();
    }
}