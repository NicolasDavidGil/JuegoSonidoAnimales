using System.Media;

namespace Vista
{
    public partial class Form4 : Form
    {
        private bool firstPlay = true;
        private SoundPlayer? sp;
        private readonly System.Windows.Forms.Timer pulseTimer = new() { Interval = 400 };
        private readonly Font fontNormal = new("Segoe UI", 18F, FontStyle.Bold);
        private readonly Font fontPulse = new("Segoe UI", 22F, FontStyle.Bold);
        private bool pulseBig;

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            lblSaludo.Text = "BIENVENIDO AL NIVEL 4!!";
            btnElefante.Visible = false;
            btnLobo.Visible = false;
            btnVaca.Visible = false;
            lblPregunta.Visible = false;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                sp?.Dispose();
                sp = new SoundPlayer(@"../../../Sonidos/Lobo.wav");
                sp.Play();

                if (firstPlay)
                {
                    btnLobo.Visible = true;
                    btnElefante.Visible = true;
                    btnVaca.Visible = true;
                    lblPregunta.Visible = true;
                    pulseTimer.Tick += PulseTimer_Tick;
                    pulseTimer.Start();
                    firstPlay = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al reproducir el sonido: " + ex.Message);
            }
        }

        private void btnVaca_Click(object sender, EventArgs e)
        {
            btnVaca.BackgroundImage = null;
            btnVaca.BackColor = Color.Red;
            btnVaca.Enabled = false;
        }

        private void btnElefante_Click(object sender, EventArgs e)
        {
            btnElefante.BackgroundImage = null;
            btnElefante.BackColor = Color.Red;
            btnElefante.Enabled = false;
        }

        private async void btnLobo_Click(object sender, EventArgs e)
        {
            try
            {
                pulseTimer.Stop();
                sp?.Stop();
                sp?.Dispose();
                sp = null;
                FormExito exito = new FormExito(1);
                this.Hide();
                Interactor.MostrarCargando(exito);
                await Interactor.EsperaLoadAsync();
                Interactor.OcultarCargando(exito);

                Form5 cinco = new Form5();
                cinco.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el siguiente nivel: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            pulseTimer.Stop();
            sp?.Stop();
            sp?.Dispose();
            sp = null;
            FormInicio inicio = new();
            inicio.Show();
            this.Close();
        }

        private void PulseTimer_Tick(object? sender, EventArgs e)
        {
            pulseBig = !pulseBig;
            lblPregunta.Font = pulseBig ? fontPulse : fontNormal;
        }
    }
}
