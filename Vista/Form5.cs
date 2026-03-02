using System.Media;

namespace Vista
{
    public partial class Form5 : Form
    {
        private bool firstPlay = true;
        private SoundPlayer? sp;
        private readonly System.Windows.Forms.Timer pulseTimer = new() { Interval = 400 };
        private readonly Font fontNormal = new("Segoe UI", 18F, FontStyle.Bold);
        private readonly Font fontPulse = new("Segoe UI", 22F, FontStyle.Bold);
        private bool pulseBig;

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            lblSaludo.Text = "BIENVENIDO AL NIVEL 5!!";
            btnPerro.Visible = false;
            btnOveja.Visible = false;
            btnVaca.Visible = false;
            lblPregunta.Visible = false;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                sp?.Dispose();
                sp = new SoundPlayer(@"../../../Sonidos/perro.wav");
                sp.Play();

                if (firstPlay)
                {
                    btnPerro.Visible = true;
                    btnOveja.Visible = true;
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

        private async void btnPerro_Click(object sender, EventArgs e)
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

                Form6 seis = new Form6();
                seis.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al finalizar el juego: " + ex.Message);
            }
        }

        private void btnOveja_Click(object sender, EventArgs e)
        {
            btnOveja.BackgroundImage = null;
            btnOveja.BackColor = Color.Red;
            btnOveja.Enabled = false;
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
