using System.Media;
using Vista.Properties;

namespace Vista
{
    public partial class Form1 : Form
    {
        public string? nombreJug;
        private bool firstPlay = true;
        private SoundPlayer? sp;
        private readonly System.Windows.Forms.Timer pulseTimer = new() { Interval = 400 };
        private readonly Font fontNormal = new("Segoe UI", 18F, FontStyle.Bold);
        private readonly Font fontPulse = new("Segoe UI", 22F, FontStyle.Bold);
        private bool pulseBig;

        public Form1(string nombre)
        {
            InitializeComponent();
            nombreJug = nombre;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblSaludo.Text = "BIENVENIDO AL NIVEL 1 " + nombreJug?.ToUpper() + "!! VAMOS A EMPEZAR...";
            btnCaballo.Visible = false;
            btnPerro.Visible = false;
            btnVaca.Visible = false;
            lblPregunta.Visible = false;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                sp?.Dispose();
                sp = new SoundPlayer(@"../../../Sonidos/vaca.wav");
                sp.Play();

                if (firstPlay)
                {
                    btnCaballo.Visible = true;
                    btnPerro.Visible = true;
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

        private async void btnVaca_Click(object sender, EventArgs e)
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

                Form2 dos = new Form2();
                dos.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el siguiente nivel: " + ex.Message);
            }
        }

        private void btnPerro_Click(object sender, EventArgs e)
        {
            btnPerro.BackgroundImage = null;
            btnPerro.BackColor = Color.Red;
            btnPerro.Enabled = false;
        }

        private void btnCaballo_Click(object sender, EventArgs e)
        {
            btnCaballo.BackgroundImage = null;
            btnCaballo.BackColor = Color.Red;
            btnCaballo.Enabled = false;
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
