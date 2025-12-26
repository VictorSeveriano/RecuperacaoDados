#nullable disable
using RecuperacaoDados1.Abstrato;
using Microsoft.Win32.SafeHandles;
using RecuperacaoDados1.ImplementacaoWL;
using System;
using System.IO;
using System.Runtime.InteropServices;


//  Namespace para implementação específica do Windows
namespace RecuperacaoDados1.ImplementacaoWL 
{
    public class DriverWindows : DriverDiscoBase
    {
        private SafeFileHandle _handle;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern SafeFileHandle CreateFile(
            string lpFileName, uint dwDesiredAccess, uint dwShareMode,
            IntPtr lpSecurityAttributes, uint dwCreationDisposition,
            uint dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadFile(
            SafeFileHandle hFile, byte[] lpBuffer, uint nNumberOfBytesToRead,
            out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteFile(
            SafeFileHandle hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite,
            out uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetFilePointerEx(
            SafeFileHandle hFile, long liDistanceToMove,
            out long lpNewFilePointer, uint dwMoveMethod);


        // Abre o disco físico ou partição
        public override void AbrirDisco(string caminho)
        {
            string caminhoFormatado;
            // Exemplo de caminho, "0" para disco físico 0, ou "C:" para partição C
            if (char.IsDigit(caminho[0]))
                caminhoFormatado = $@"\\.\PhysicalDrive{caminho}";
            else
            {
                string letra = caminho.Replace(":", "");
                caminhoFormatado = $@"\\.\{letra}:";
            }

            uint acesso = 0x80000000 | 0x40000000;
            uint compartilhamento = 0x00000003;

            _handle = CreateFile(caminhoFormatado, acesso, compartilhamento, IntPtr.Zero, 3, 0, IntPtr.Zero);

            if (_handle.IsInvalid)
            {
                int erro = Marshal.GetLastWin32Error();
                throw new IOException($"Falha ao abrir disco. Erro Win32: {erro}. (É Admin?)");
            }
            CaminhoDispositivo = caminhoFormatado;
        }

        // Lê um setor específico do disco
        public override byte[] LerSetor(long numeroSetor)
        {
            byte[] buffer = new byte[TAMANHO_SETOR];
            if (!SetFilePointerEx(_handle, numeroSetor * TAMANHO_SETOR, out _, 0)) return null;
            if (!ReadFile(_handle, buffer, (uint)TAMANHO_SETOR, out _, IntPtr.Zero)) return null;
            return buffer;
        }

        public override void EscreverSetor(long numeroSetor, byte[] dados)
        {
            if (!SetFilePointerEx(_handle, numeroSetor * TAMANHO_SETOR, out _, 0)) return;
            WriteFile(_handle, dados, (uint)TAMANHO_SETOR, out _, IntPtr.Zero);
        }

        public override long ObterTamanhoTotal() => 0;
        public override void Dispose() => _handle?.Dispose();
    }
}