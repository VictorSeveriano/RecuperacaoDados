using System;

namespace RecuperacaoDados1.Abstrato
{
    // Representa um arquivo encontrado 
    public class ArquivoRecuperavel
    {
        public string NomeSugerido { get; set; }
        public string Extensao     { get; set; }
        public long   SetorInicial { get; set; }
        public double Saude        { get; set; }
    }

    // Representa uma partição encontrada ou a ser criada.
    public class InfoParticao
    {
        public string TipoSistemaArquivos { get; set; } // NTFS, EXT4, FAT32
        public long SetorInicio  { get; set; }
        public long SetorFim     { get; set; }
        public long TamanhoBytes { get; set; }
        public bool EstaAtiva    { get; set; }
    }

    // Classe pai que define como qualquer driver de disco deve se comportar.
    public abstract class DriverDiscoBase : IDisposable
    {
        protected const int TAMANHO_SETOR = 512;
        protected string CaminhoDispositivo;

        // Abre a conexão com o disco físico.
        public abstract void AbrirDisco(string caminho);

        // Lê dados brutos. Usado para scan de arquivos
        public abstract byte[] LerSetor(long numeroSetor);

        // Escreve dados brutos. Usado para recriar partições ou corrigir MBR.
        public abstract void EscreverSetor(long numeroSetor, byte[] dados);

        // Retorna o tamanho total do disco em bytes.
        public abstract long ObterTamanhoTotal();

        public abstract void Dispose();
    }
}