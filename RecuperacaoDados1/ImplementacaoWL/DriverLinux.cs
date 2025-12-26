using RecuperacaoDados1.Abstrato;
using System;
using System.IO;

namespace RecuperacaoDados1.ImplementacaoWL
{
    // Implementação específica para Linux.
    public class DriverLinux : DriverDiscoBase
    {
        private FileStream _streamDisco;

        public override void AbrirDisco(string caminho)
        {
            // Exemplo de caminho: "/dev/sdb"
            if (!File.Exists(caminho))
                throw new FileNotFoundException($"Dispositivo {caminho} não encontrado.");

            try
            {
                // FileShare.None bloqueia outros processos para evitar corrupção
                _streamDisco = new FileStream(caminho, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                CaminhoDispositivo = caminho;
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Permissão negada. Execute o programa com 'sudo'.");
            }
        }

        // Lê um setor específico do disco.
        public override byte[] LerSetor(long numeroSetor)
        {
            byte[] buffer = new byte[TAMANHO_SETOR];
            _streamDisco.Seek(numeroSetor * TAMANHO_SETOR, SeekOrigin.Begin);

            int lidos = _streamDisco.Read(buffer, 0, TAMANHO_SETOR);
            if (lidos < TAMANHO_SETOR) throw new IOException("Fim do disco atingido ou erro de leitura.");

            return buffer;
        }

        public override void EscreverSetor(long numeroSetor, byte[] dados)
        {
            if (dados.Length != TAMANHO_SETOR) throw new ArgumentException($"Buffer deve ter {TAMANHO_SETOR} bytes");

            _streamDisco.Seek(numeroSetor * TAMANHO_SETOR, SeekOrigin.Begin);
            _streamDisco.Write(dados, 0, TAMANHO_SETOR);
            _streamDisco.Flush(); // Força a escrita física imediata
        }

        public override long ObterTamanhoTotal()
        {
            return _streamDisco.Length;
        }

        public override void Dispose()
        {
            _streamDisco?.Dispose();
        }
    }
}