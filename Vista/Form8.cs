using System.Media;

namespace Vista
{
    public partial class Form8 : Form
    {
        private bool firstPlay = true;
        private SoundPlayer? sp;
        private readonly System.Windows.Forms.Timer pulseTimer = new() { Interval = 400 };
        private readonly Font fontNormal = new("Segoe UI", 18F, FontStyle.Bold);
        private readonly Font fontPulse = new("Segoe UI", 22F, FontStyle.Bold);
        private bool pulseBig;

        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            lblSaludo.Text = "BIENVENIDO AL NIVEL 8 - FINAL!!";
            btnElefante.Visible = false;
            btnLobo.Visible = false;
            btnPerro.Visible = false;
            lblPregunta.Visible = false;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                sp?.Dispose();
                sp = new SoundPlayer(@"../../../Sonidos/elefante.wav");
                sp.Play();

                if (firstPlay)
                {
                    btnElefante.Visible = true;
                    btnLobo.Visible = true;
                    btnPerro.Visible = true;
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

        private void btnLobo_Click(object sender, EventArgs e)
        {
            btnLobo.BackgroundImage = null;
            btnLobo.BackColor = Color.Red;
            btnLobo.Enabled = false;
        }

        private void btnPerro_Click(object sender, EventArgs e)
        {
            btnPerro.BackgroundImage = null;
            btnPerro.BackColor = Color.Red;
            btnPerro.Enabled = false;
        }

        private async void btnElefante_Click(object sender, EventArgs e)
        {
            try
            {
                pulseTimer.Stop();
                sp?.Stop();
                sp?.Dispose();
                sp = null;
                FormExito exito = new FormExito(0);
                this.Hide();
                Interactor.MostrarCargando(exito);
                await Interactor.EsperaLoadAsync();
                Interactor.OcultarCargando(exito);

                FormInicio inicio = new();
                inicio.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al finalizar el juego: " + ex.Message);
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
