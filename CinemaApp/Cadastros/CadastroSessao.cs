using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;

namespace CinemaApp.Cadastros
{
    public partial class CadastroSessao : CadastroBase
    {
        private readonly IBaseService<Sessao> _sessaoService;
        private readonly IBaseService<Filme> _filmeService;
        private readonly IBaseService<Sala> _salaService;
        private List<SessaoViewModel> _sessoes = new();
        private List<FilmeViewModel> _filmes = new();
        private List<SalaViewModel> _salas = new();
        private long _precoCentavos = 0;

        public CadastroSessao(
            IBaseService<Sessao> sessaoService,
            IBaseService<Filme> filmeService,
            IBaseService<Sala> salaService)
        {
            _sessaoService = sessaoService;
            _filmeService = filmeService;
            _salaService = salaService;
            InitializeComponent();
            CarregaCombos();

            txtPreco.Mask = string.Empty;       
            txtPreco.ShortcutsEnabled = false;  
            txtPreco.KeyPress += txtPreco_KeyPress;
            txtPreco.KeyDown += txtPreco_KeyDown;
            AtualizaPreco(0);
        }

        private void AtualizaPreco(long centavos)
        {
            _precoCentavos = centavos;
            txtPreco.Text = (centavos / 100m).ToString("N2"); 
            txtPreco.SelectionStart = txtPreco.Text.Length;   
        }

        private void txtPreco_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                if (_precoCentavos * 10 + (e.KeyChar - '0') <= 99999)
                    AtualizaPreco(_precoCentavos * 10 + (e.KeyChar - '0'));
            }
            else if (e.KeyChar == (char)Keys.Back)
            {
                AtualizaPreco(_precoCentavos / 10); 
            }
            e.Handled = true; 
        }

        private void txtPreco_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                AtualizaPreco(0); 
                e.SuppressKeyPress = true;
            }
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            AtualizaPreco(0); 
        }

        private void PreencheTela(Sessao sessao)
        {
            cboFilme.SelectedItem = _filmes.FirstOrDefault(f => f.Id == sessao.Filme?.Id);
            cboSala.SelectedItem = _salas.FirstOrDefault(s => s.Id == sessao.Sala?.Id);
            dtpData.Value = sessao.Data;
            dtpHora.Value = DateTime.Today.Add(sessao.Data.TimeOfDay);
            AtualizaPreco((long)(sessao.Preco * 100));
        }

        private void CarregaCombos()
        {
            _filmes = _filmeService.ReadAll<FilmeViewModel>().ToList();
            cboFilme.DisplayMember = nameof(FilmeViewModel.Nome);
            cboFilme.ValueMember = nameof(FilmeViewModel.Id);
            cboFilme.DataSource = _filmes;
            cboFilme.SelectedIndex = -1;

            _salas = _salaService.ReadAll<SalaViewModel>().ToList();
            cboSala.DisplayMember = nameof(SalaViewModel.Numero);
            cboSala.ValueMember = nameof(SalaViewModel.Id);
            cboSala.DataSource = _salas;
            cboSala.SelectedIndex = -1;
        }

        private void PreencheObjeto(Sessao sessao)
        {
            sessao.Filme = _filmeService.ReadById<Filme>(Convert.ToInt32(cboFilme.SelectedValue));
            sessao.Sala = _salaService.ReadById<Sala>(Convert.ToInt32(cboSala.SelectedValue));
            sessao.Data = dtpData.Value.Date;
            sessao.Data += dtpHora.Value.TimeOfDay;
            sessao.Preco = _precoCentavos / 100m;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var sessao = _sessaoService.ReadById<Sessao>(id);
                    PreencheObjeto(sessao);
                    _sessaoService.Update<Sessao, Sessao, SessaoValidator>(sessao);
                }
                else
                {
                    var sessao = new Sessao();
                    PreencheObjeto(sessao);
                    _sessaoService.Create<Sessao, Sessao, SessaoValidator>(sessao);
                }

                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _sessaoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _sessoes = _sessaoService.ReadAll<SessaoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _sessoes;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var sessao = _sessaoService.ReadById<Sessao>(id);

            txtId.Text = sessao.Id.ToString();
            PreencheTela(sessao);
        }

    }
}
