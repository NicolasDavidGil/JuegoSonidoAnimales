using Vista.Properties;

namespace Vista
{
    public partial class FormExito : Form
    {
        private readonly int auxiliar;
        private readonly System.Windows.Forms.Timer dotsTimer = new() { Interval = 400 };
        private int dotCount;
        private string baseSubtitle = "";

        public FormExito(int aux)
        {
            InitializeComponent();
            auxiliar = aux;
        }

        private void FormExito_Load(object sender, EventArgs e)
        {
            ptbExito.Image = Resources.correcto;

            if (auxiliar == 1)
            {
                lblCargando.Text = "¡NIVEL COMPLETADO!";
                baseSubtitle = "Cargando siguiente nivel";
            }
            else
            {
                lblCargando.Text = "¡FELICIDADES, GANASTE!";
                baseSubtitle = "Volviendo al menú principal";
            }

            lblSubtitulo.Text = baseSubtitle + "...";
            dotsTimer.Tick += DotsTimer_Tick;
            dotsTimer.Start();
        }

        private void DotsTimer_Tick(object? sender, EventArgs e)
        {
            dotCount = (dotCount + 1) % 3;
            lblSubtitulo.Text = baseSubtitle + new string('.', dotCount + 1);
        }
    }
}
