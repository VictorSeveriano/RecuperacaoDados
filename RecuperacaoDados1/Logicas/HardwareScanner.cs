using System;
using System.Collections.Generic;
using System.Management; 
using System.Linq;

// Namespace para lógica de hardware
namespace RecuperacaoDados1.Logicas
{
    public class InfoDiscoFisico
    {
        public int    Indice       { get; set; }
        public string Modelo       { get; set; }
        public string Interface    { get; set; }
        public long   TamanhoBytes { get; set; }
        public string Caminho      { get; set; }

        // Propriedade para exibir informações formatadas
        public string ExibirFormatado
        {
            get
            {
                double gb = TamanhoBytes / (1024.0 * 1024.0 * 1024.0);
                return $"[{Indice}] {Modelo} ({gb:F2} GB) - {Interface}";
            }
        }
    }

    public static class HardwareScanner
    {
        public static List<InfoDiscoFisico> ListarDiscosFisicos()
        {
            var lista = new List<InfoDiscoFisico>();

            try
            {

                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");

                foreach (ManagementObject wmi_HD in searcher.Get())
                {
                    var disco          = new InfoDiscoFisico();
                    disco.Modelo       = wmi_HD["Model"]?.ToString();
                    disco.Interface    = wmi_HD["InterfaceType"]?.ToString();
                    disco.TamanhoBytes = Convert.ToInt64(wmi_HD["Size"]);
                    disco.Caminho      = wmi_HD["DeviceID"]?.ToString();
                    disco.Indice       = Convert.ToInt32(wmi_HD["Index"]);

                    lista.Add(disco);
                }
            }
            catch (Exception)
            {
                // Se der erro, retorna lista vazia ou lança um throw
            }

            return lista.OrderBy(x => x.Indice).ToList();
        }
    }
}