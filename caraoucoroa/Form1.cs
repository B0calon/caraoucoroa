using caraoucoroa.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace caraoucoroa
{
    public partial class Form1 : Form
    {
        private Moeda _moeda;
        private string _escolhaUsuario;
        private int _contadorAnimacao;
        private int _vitorias;
        private int _derrotas;

        private Image _imagemCara;
        private Image _imagemCoroa;

        private const int QUANTIDADE_TROCAS_ANIMACAO = 10;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _moeda = new Moeda();
            _vitorias = 0;
            _derrotas = 0;

            _imagemCara = Image.FromFile(
                Path.Combine(Application.StartupPath, "Imagens", "cara.png"));
            _imagemCoroa = Image.FromFile(
                Path.Combine(Application.StartupPath, "Imagens", "coroa.png"));

            picMoeda.Image = _imagemCara;

            AtualizarPlacar();
        }

      

        private void btnCara_Click(object sender, EventArgs e)
        {
            IniciarJogada("Cara");
        }

        private void btnCoroa_Click(object sender, EventArgs e)
        {
            IniciarJogada("Coroa");
        }

        private void IniciarJogada(string escolha)
        {
            _escolhaUsuario = escolha;

      
            btnCara.Enabled = false;
            btnCoroa.Enabled = false;

            lblResultado.Text = "";
            _contadorAnimacao = 0;

            timerAnimacao.Enabled = true;
        }


        private void timerAnimacao_Tick(object sender, EventArgs e)
        {
         
            if (picMoeda.Image == _imagemCara)
            {
                picMoeda.Image = _imagemCoroa;
            }
            else
            {
                picMoeda.Image = _imagemCara;
            }

            _contadorAnimacao++;

            if (_contadorAnimacao >= QUANTIDADE_TROCAS_ANIMACAO)
            {
                timerAnimacao.Enabled = false;
                RevelarResultado();
            }
        }

       
        private void RevelarResultado()
        {
            string resultadoSorteio = _moeda.Sortear();

            picMoeda.Image = (resultadoSorteio == "Cara") ? _imagemCara : _imagemCoroa;

            bool ganhou = _moeda.Ganhou(_escolhaUsuario, resultadoSorteio);

            if (ganhou)
            {
                lblResultado.Text = "Você ganhou! Saiu " + resultadoSorteio;
                lblResultado.ForeColor = Color.Green;
                _vitorias++;
            }
            else
            {
                lblResultado.Text = "Você perdeu!";
                lblResultado.ForeColor = Color.Red;
                _derrotas++;
            }

            AtualizarPlacar();

            btnCara.Enabled = true;
            btnCoroa.Enabled = true;
        }

        private void AtualizarPlacar()
        {
            lblPlacar.Text = $"Vitórias: {_vitorias}  |  Derrotas: {_derrotas}";
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            _vitorias = 0;
            _derrotas = 0;
            AtualizarPlacar();
            lblResultado.Text = "";
            picMoeda.Image = _imagemCara;
        }
    }
}
