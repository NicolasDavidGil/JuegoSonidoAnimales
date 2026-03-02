using System.Media;

namespace Vista
{
    public partial class Form2 : Form
    {
        private bool firstPlay = true;
        private SoundPlayer? sp;
        private readonly System.Windows.Forms.Timer pulseTimer = new() { Interval = 400 };
        private readonly Font fontNormal = new("Segoe UI", 18F, FontStyle.Bold);
        private readonly Font fontPulse = new("Segoe UI", 22F, FontStyle.Bold);
        private bool pulseBig;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            lblSaludo.Text = "BIENVENIDO AL NIVEL 2!!";
            btnCaballo.Visible = false;
            btnGato.Visible = false;
            btnLeon.Visible = false;
            lblPregunta.Visible = false;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                sp?.Dispose();
                sp = new SoundPlayer(@"../../../Sonidos/LION1.wav");
                sp.Play();

                if (firstPlay)
                {
                    btnCaballo.Visible = true;
                    btnGato.Visible = true;
                    btnLeon.Visible = true;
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

        private void btnGato_Click(object sender, EventArgs e)
        {
            btnGato.BackgroundImage = null;
            btnGato.BackColor = Color.Red;
            btnGato.Enabled = false;
        }

        private async void btnLeon_Click(object sender, EventArgs e)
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

                Form3 tres = new Form3();
                tres.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el siguiente nivel: " + ex.Message);
            }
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
