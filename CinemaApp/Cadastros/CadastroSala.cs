using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;


namespace CinemaApp.Cadastros
{
    public partial class CadastroSala : CadastroBase
    {
        private readonly IBaseService<Sala> _salaService;
        private List<SalaViewModel> _salas = new();

        public CadastroSala(IBaseService<Sala> salaService)
        {
            _salaService = salaService;
            InitializeComponent();

            nudCapacidade.Enabled = false;
            nudCapacidade.Maximum = nudFileiras.Maximum * nudAssentos.Maximum;
            nudFileiras.ValueChanged += (s, e) => CalculaCapacidade();
            nudAssentos.ValueChanged += (s, e) => CalculaCapacidade();
            CalculaCapacidade();
        }

        private void CalculaCapacidade()
        {
            nudCapacidade.Value = nudFileiras.Value * nudAssentos.Value;
        }

        private bool NumeroJaExiste(int numero, int idAtual)
        {
            return _salaService.ReadAll<SalaViewModel>()
                .Any(s => s.Numero == numero && s.Id != idAtual);
        }

        private void PreencheObjeto(Sala sala)
        {
            sala.Numero = (int)nudNumero.Value;
            sala.Fileiras = (int)nudFileiras.Value;
            sala.Assentos = (int)nudAssentos.Value;
            sala.Capacidade = sala.Fileiras * sala.Assentos; 
        }

        private void PreencheTela(Sala sala)
        {
            nudNumero.Value = sala.Numero;
            nudFileiras.Value = sala.Fileiras;
            nudAssentos.Value = sala.Assentos;
            CalculaCapacidade(); 
        }

        protected override void Salvar()
        {
            try
            {
                var idAtual = IsEditMode ? Convert.ToInt32(txtId.Text) : 0;
                if (NumeroJaExiste((int)nudNumero.Value, idAtual))
                {
                    MessageBox.Show($"Já existe uma sala com o número {nudNumero.Value}!", "Atenção",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudNumero.Focus();
                    return;
                }

                if (IsEditMode)
                {
                    var sala = _salaService.ReadById<Sala>(idAtual);
                    PreencheObjeto(sala);
                    _salaService.Update<Sala, Sala, SalaValidator>(sala);
                }
                else
                {
                    var sala = new Sala();
                    PreencheObjeto(sala);
                    _salaService.Create<Sala, Sala, SalaValidator>(sala);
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
                _salaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _salas = _salaService.ReadAll<SalaViewModel>().ToList();
            dataGridViewConsulta.DataSource = _salas;

        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var sala = _salaService.ReadById<Sala>(id);

            txtId.Text = sala.Id.ToString();
            PreencheTela(sala);
        }
    }
}