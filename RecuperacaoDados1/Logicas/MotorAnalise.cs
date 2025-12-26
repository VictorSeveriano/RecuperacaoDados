#nullable disable
using System;
using System.Text;
using System.IO;
using RecuperacaoDados1.Abstrato;
using System.Linq;

namespace RecuperacaoDados1.Logicas
{
    public static class MotorAnalise
    {
        // Assinaturas de arquivos comuns
        private static readonly byte[] SIG_JPG = { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] SIG_PNG = { 0x89, 0x50, 0x4E, 0x47 };
        private static readonly byte[] SIG_PDF = { 0x25, 0x50, 0x44, 0x46 };
        private static readonly byte[] SIG_ZIP = { 0x50, 0x4B, 0x03, 0x04 };
        private static readonly byte[] SIG_ID3 = { 0x49, 0x44, 0x33 };       // MP3 com Tag
        private static readonly byte[] SIG_MP4 = { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70 }; // ftyp mp42

        public static ArquivoRecuperavel IdentificarArquivo(byte[] dados, long setorAtual)
        {
            // IMAGENS
            if (Match(dados, SIG_JPG)) return Gerar(setorAtual, "jpg", "Foto");
            if (Match(dados, SIG_PNG)) return Gerar(setorAtual, "png", "Imagem");

            // DOCUMENTOS
            if (Match(dados, SIG_PDF))
            {
                string titulo = TentarLerTexto(dados, "/Title (", ")");
                return Gerar(setorAtual, "pdf", titulo ?? "Documento");
            }

            // MP3 
            if (Match(dados, SIG_ID3)) return Gerar(setorAtual, "mp3", "Musica");


            // OFFICE / ZIP
            if (Match(dados, SIG_ZIP))
            {
                string txt = Encoding.ASCII.GetString(dados);
                if (txt.Contains("word/")) return Gerar(setorAtual, "docx", "Word");
                if (txt.Contains("xl/")) return Gerar(setorAtual, "xlsx", "Excel");
                if (txt.Contains("ppt/")) return Gerar(setorAtual, "pptx", "Slide");
                return Gerar(setorAtual, "zip", "Arquivo_Zip");
            }

            // VÍDEO 
            if (dados.Length > 8 && dados[4] == 0x66 && dados[5] == 0x74 && dados[6] == 0x79 && dados[7] == 0x70)
                return Gerar(setorAtual, "mp4", "Video");

            return null;
        }

        private static ArquivoRecuperavel Gerar(long setor, string ext, string nomeBase)
        {
            string nomeLimpo = new string(nomeBase.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == ' ').ToArray());
            if (string.IsNullOrWhiteSpace(nomeLimpo)) nomeLimpo = "Arquivo";

            return new ArquivoRecuperavel
            {
                Extensao = ext,
                NomeSugerido = $"{nomeLimpo}_{setor}.{ext}",
                SetorInicial = setor,
                Saude = 1.0
            };
        }

        private static string TentarLerTexto(byte[] dados, string inicio, string fim)
        {
            try
            {
                string conteudo = Encoding.ASCII.GetString(dados);
                int idxA = conteudo.IndexOf(inicio);
                if (idxA != -1)
                {
                    idxA += inicio.Length;
                    int idxB = conteudo.IndexOf(fim, idxA);
                    if (idxB != -1 && (idxB - idxA) < 50 && (idxB - idxA) > 1)
                        return conteudo.Substring(idxA, idxB - idxA);
                }
            }
            catch { }
            return null;
        }

        private static bool Match(byte[] dados, byte[] sig)
        {
            if (dados.Length < sig.Length) return false;
            for (int i = 0; i < sig.Length; i++) if (dados[i] != sig[i]) return false;
            return true;
        }
    }
}