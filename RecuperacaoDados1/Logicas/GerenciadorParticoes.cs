#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using RecuperacaoDados1.Abstrato;

namespace RecuperacaoDados1.Logicas
{
    public class GerenciadorParticoes
    {
        private DriverDiscoBase _driver;

        public GerenciadorParticoes(DriverDiscoBase driver)
        {
            _driver = driver;
        }

        // Atualizado para aceitar 'checarCancelamento'
        public List<InfoParticao> BuscarParticoesPerdidas(long setorInicio, long setorFim, Action<double> reportarProgresso, Func<bool> checarCancelamento)
        {
            var lista = new List<InfoParticao>();
            long total = setorFim - setorInicio;

            // Pula de 2048 em 2048 setores 
            for (long i = setorInicio; i < setorFim; i += 2048)
            {
                // Se o botão PARAR foi clicado, sai do loop imediatamente
                if (checarCancelamento()) break;

                if (i % (2048 * 20) == 0) // Atualiza a cada 20MB lidos
                {
                    double pct = (double)(i - setorInicio) / total * 100.0;
                    reportarProgresso(pct);
                }

                try
                {
                    byte[] dados = _driver.LerSetor(i);
                    // Checa assinatura de boot 0x55AA
                    if (dados[510] == 0x55 && dados[511] == 0xAA)
                    {
                        string fs = IdentificarFS(dados);
                        if (fs != "Desconhecido")
                        {
                            lista.Add(new InfoParticao { TipoSistemaArquivos = fs, SetorInicio = i });
                        }
                    }
                }
                catch { }
            }
            return lista;
        }

        public void RestaurarParticao(InfoParticao part)
        {
            byte idSistema = part.TipoSistemaArquivos == "NTFS" ? (byte)0x07 : (byte)0x0C; // 0x0C = FAT32
            // Cria partição ocupando quase todo o disco restante (simplificado para recuperação)
            CriarEntradaMBR(part.SetorInicio, 0xFFFFFFFF, idSistema);
        }

        private void CriarEntradaMBR(long inicio, uint tamanho, byte tipo)
        {
            byte[] mbr = _driver.LerSetor(0);

            int offset = -1;
            for (int i = 0; i < 4; i++)
            {
                int off = 446 + (i * 16);
                if (mbr[off + 4] == 0x00) { offset = off; break; }
            }

            if (offset == -1) throw new Exception("MBR cheia.");

            mbr[offset] = 0x80; // Bootable
            mbr[offset + 4] = tipo;

            Array.Copy(BitConverter.GetBytes((uint)inicio), 0, mbr, offset + 8, 4);
            Array.Copy(BitConverter.GetBytes(tamanho), 0, mbr, offset + 12, 4);

            _driver.EscreverSetor(0, mbr);
        }

        private string IdentificarFS(byte[] d)
        {
            string s = Encoding.ASCII.GetString(d);
            if (s.Contains("NTFS")) return "NTFS";
            if (s.Contains("FAT32") || s.Contains("MSDOS")) return "FAT32";
            return "Desconhecido";
        }
    }
}