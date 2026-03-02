using System.Media;

namespace Vista
{
    public partial class Form7 : Form
    {
        private bool firstPlay = true;
        private SoundPlayer? sp;
        private readonly System.Windows.Forms.Timer pulseTimer = new() { Interval = 400 };
        private readonly Font fontNormal = new("Segoe UI", 18F, FontStyle.Bold);
        private readonly Font fontPulse = new("Segoe UI", 22F, FontStyle.Bold);
        private bool pulseBig;

        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            lblSaludo.Text = "BIENVENIDO AL NIVEL 7!!";
            btnCaballo.Visible = false;
            btnElefante.Visible = false;
            btnGallo.Visible = false;
            lblPregunta.Visible = false;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                sp?.Dispose();
                sp = new SoundPlayer(@"../../../Sonidos/caballo.wav");
                sp.Play();

                if (firstPlay)
                {
                    btnCaballo.Visible = true;
                    btnElefante.Visible = true;
                    btnGallo.Visible = true;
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

        private void btnElefante_Click(object sender, EventArgs e)
        {
            btnElefante.BackgroundImage = null;
            btnElefante.BackColor = Color.Red;
            btnElefante.Enabled = false;
        }

        private void btnGallo_Click(object sender, EventArgs e)
        {
            btnGallo.BackgroundImage = null;
            btnGallo.BackColor = Color.Red;
            btnGallo.Enabled = false;
        }

        private async void btnCaballo_Click(object sender, EventArgs e)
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

                Form8 ocho = new Form8();
                ocho.Show();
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
