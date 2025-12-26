#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using RecuperacaoDados1.Abstrato;
using RecuperacaoDados1.ImplementacaoWL;
using RecuperacaoDados1.Logicas;

namespace RecuperacaoDados1
{
    public partial class MainForm : Form
    {
        private DriverDiscoBase _driverAtual;
        private long _totalSetoresDisco = 0;
        private bool _cancelarOperacao = false;

        public MainForm()
        {
            InitializeComponent();
        }

        // --- EVENTOS ---
        private async void BtnListarDiscos_Click(object sender, EventArgs e)
        {
            Log("Listando discos (Aguarde)...", Color.Yellow);
            comboDiscos.Items.Clear();
            await Task.Run(() =>
            {
                try
                {
                    var lista = HardwareScanner.ListarDiscosFisicos();
                    Invoke(new Action(() => {
                        foreach (var disco in lista)
                            comboDiscos.Items.Add(new ItemDisco { Texto = disco.ExibirFormatado, Id = disco.Indice, TamanhoBytes = disco.TamanhoBytes });
                        if (comboDiscos.Items.Count > 0)
                        {
                            comboDiscos.SelectedIndex = 0;
                            Log("Discos listados!", Color.Lime);
                        }
                        else Log("Nenhum disco encontrado.", Color.Orange);
                    }));
                }
                catch (Exception ex) { Invoke(new Action(() => Log("Erro: " + ex.Message, Color.Red))); }
            });
        }

        private void BtnConectar_Click(object sender, EventArgs e)
        {
            if (comboDiscos.SelectedIndex == -1) return;
            try
            {
                var item = (ItemDisco)comboDiscos.SelectedItem;
                _totalSetoresDisco = item.TamanhoBytes / 512;
                if (_totalSetoresDisco <= 0) _totalSetoresDisco = 976562500; // Fallback

                Log($"Conectando Drive {item.Id}...", Color.Yellow);
                _driverAtual = new DriverWindows();
                _driverAtual.AbrirDisco(item.Id.ToString());
                Log("Conectado.", Color.Lime);
                btnScanArquivos.Enabled = true;
                btnScanParticoes.Enabled = true;
            }
            catch (Exception ex) { Log("Erro: " + ex.Message, Color.Red); }
        }

        private void BtnParar_Click(object sender, EventArgs e)
        {
            _cancelarOperacao = true;
            Log("Solicitando parada...", Color.Red);
        }

        // --- SCAN DE ARQUIVOS INTELIGENTE (CARVING) ---
        private async void BtnScanArquivos_Click(object sender, EventArgs e)
        {
            string pastaDestino = "";
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Selecione onde salvar";
                fbd.UseDescriptionForTitle = true;
                if (fbd.ShowDialog() != DialogResult.OK) return;
                pastaDestino = fbd.SelectedPath;
            }

            Log($"Iniciando varredura...", Color.White);
            _cancelarOperacao = false;
            btnParar.Enabled = true;
            AlternarBotoes(false);

            int arquivosAchados = 0;
            await Task.Run(() =>
            {
                for (long i = 0; i < _totalSetoresDisco; i++)
                {
                    if (_cancelarOperacao) break;

                    // Atualiza UI
                    if (i % 5000 == 0) Invoke(new Action(() => AtualizarBarra((double)i / _totalSetoresDisco * 100.0)));

                    try
                    {
                        var dados = _driverAtual.LerSetor(i);
                        if (dados == null) break;

                        var info = MotorAnalise.IdentificarArquivo(dados, i);

                        if (info != null)
                        {
                            Invoke(new Action(() => Log($"[Arquivo encontrado,] {info.NomeSugerido}", Color.Cyan)));

                            // Define limites baseados no tipo de arquivo
                            long limiteSetores = 100000; // Padrão: 50MB
                            if (info.Extensao == "mp4" || info.Extensao == "avi" || info.Extensao == "mov")
                                limiteSetores = 4000000; // Vídeo: ~2GB
                            else if (info.Extensao == "jpg" || info.Extensao == "png")
                                limiteSetores = 20000;   // Imagem: ~10MB

                            string caminho = Path.Combine(pastaDestino, info.NomeSugerido);
                            using (var fs = new FileStream(caminho, FileMode.Create))
                            {
                                fs.Write(dados, 0, dados.Length); // Escreve header

                                // LOOP DE CARVING: Lê até achar outro arquivo ou estourar o limite
                                long setoresSalvos = 0;
                                for (long k = 1; k < limiteSetores; k++)
                                {
                                    if (_cancelarOperacao) break;
                                    try
                                    {
                                        byte[] proximoSetor = _driverAtual.LerSetor(i + k);

                                        // Checa colisão: Se achou cabeçalho de OUTRO arquivo, para de salvar este.
                                        // Verificamos a cada setor para garantir precisão
                                        if (MotorAnalise.IdentificarArquivo(proximoSetor, i + k) != null)
                                        {
                                            // Encontrou outro arquivo começando aqui!
                                            // Finaliza o atual para não misturar dados.
                                            break;
                                        }

                                        fs.Write(proximoSetor, 0, proximoSetor.Length);
                                        setoresSalvos++;
                                    }
                                    catch { break; }
                                }

                                // Avança o loop principal o tanto que já lemos/salvamos
                                i += setoresSalvos;
                            }
                            arquivosAchados++;
                        }
                    }
                    catch { break; }
                }
            });

            if (_cancelarOperacao) Log("Parado.", Color.Red);
            else { AtualizarBarra(100.0); Log("Concluído.", Color.Lime); }

            btnParar.Enabled = false;
            AlternarBotoes(true);
            try { System.Diagnostics.Process.Start("explorer.exe", pastaDestino); } catch { }
        }

        // --- MANTIDO IGUAL ---
        private async void BtnScanParticoes_Click(object sender, EventArgs e)
        {
            Log("Buscando partições...", Color.Orange);
            _cancelarOperacao = false;
            btnParar.Enabled = true;
            AlternarBotoes(false);

            var ger = new GerenciadorParticoes(_driverAtual);
            await Task.Run(() => {
                var lista = ger.BuscarParticoesPerdidas(0, _totalSetoresDisco,
                    (pct) => Invoke(new Action(() => AtualizarBarra(pct))),
                    () => _cancelarOperacao);

                Invoke(new Action(() => {
                    if (lista.Count == 0) Log("Nenhuma partição encontrada.", Color.Red);
                    else
                    {
                        foreach (var p in lista)
                        {
                            Log($"[PARTIÇÃO] {p.TipoSistemaArquivos} setor {p.SetorInicio}", Color.Magenta);
                            if (MessageBox.Show("Restaurar?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                ger.RestaurarParticao(p);
                        }
                    }
                }));
            });
            btnParar.Enabled = false;
            AlternarBotoes(true);
        }

        private void AtualizarBarra(double val)
        {
            if (val > 100.0) val = 100.0; if (val < 0.0) val = 0.0;
            barraProgresso.Value = (int)val;
            lblPorcentagem.Text = $"{val:F2}%";
        }

        private void AlternarBotoes(bool estado)
        {
            btnScanArquivos.Enabled = estado;
            btnScanParticoes.Enabled = estado;
            btnConectar.Enabled = estado;
            btnListarDiscos.Enabled = estado;
        }

        private void Log(string t, Color c)
        {
            if (txtLog.IsDisposed) return;
            txtLog.SelectionColor = c;
            txtLog.AppendText($"{DateTime.Now:HH:mm:ss} > {t}\n");
            txtLog.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cancelarOperacao = true;
            _driverAtual?.Dispose();
            base.OnFormClosing(e);
        }

        private class ItemDisco
        {
            public string Texto { get; set; }
            public int Id { get; set; }
            public long TamanhoBytes { get; set; }
            public override string ToString() => Texto;
        }
    }
}