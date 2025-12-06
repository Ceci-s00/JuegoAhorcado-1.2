using JuegoAhorcado_1._2.Archivos;
using System.Media;

namespace JuegoAhorcado_1._2
{
    public partial class FormPrincipal : Form
    {
        private static Palabra palabraPartida = null;
        private static Partida partidaActual = null;
        private static int fallosActuales = 0;
        private static int tiempo = 0;
        private char[] estadoActual;

        public FormPrincipal()
        {
            InitializeComponent();
            IniciarPartida();
        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Instrucciones instrucciones = new Instrucciones();
            instrucciones.ShowDialog();
        }

        private void tick_tiempo(object sender, EventArgs e)
        {
            tiempo++;
            lblTimer.Text = $"{tiempo.ToString()}  seg";
        }

        private void IniciarPartida()
        {
            lblPista.Text = ""; // Borrar placeholder
            lblLetrasError.Text = "";
            Gestion.GenerarPalabras();
            partidaActual = new Partida();
            palabraPartida = partidaActual.palabraPartida;

            // Inicializar estado con guiones bajos
            estadoActual = new string('_', palabraPartida.Texto.Length).ToCharArray();

            lblPalabra.Text = ObtenerEstado();

            tiempo = 0;
            fallosActuales = 0;
            PintarImagen(0);
            lblLetrasError.Text = "";
        }

        // Método para comprobar si la letra existe en la palabra
        private Random rng = new Random();

        private bool ComprobarLetra(string letra)
        {
            bool encontrada = false;
            if (letra.Length != 0)
            {
                for (int i = 0; i < palabraPartida.Texto.Length; i++)
                {
                    if (palabraPartida.Texto[i] == letra[0])
                    {
                        estadoActual[i] = letra[0];
                        encontrada = true;
                        partidaActual.aciertos++;
                    }
                }

                lblPalabra.Text = ObtenerEstado();

                if (!encontrada)
                {
                    lblLetrasError.Text += $"{letra},";
                    fallosActuales++;
                    PintarImagen(fallosActuales);
                }
            }
            else
            {
                fallosActuales++;
                PintarImagen(fallosActuales);
            }


            if (fallosActuales > 11)
            {

                MostrarFinPartida(false);
            }


            if (!estadoActual.Contains('_'))
            {

                MostrarFinPartida(true);
            }

            // Mostrar pista aleatoria, 1 de cada 5 intentos
            int dado = rng.Next(0, 5);
            if (dado == 0)
            {
                MostrarPista();
            }

            return encontrada;
        }

        private void MostrarPista()
        {
            lblPista.Text = $"Pista: {palabraPartida.Pista}";
        }



        // Convierte el array de estado en string con espacios
        private string ObtenerEstado()
        {
            string resultado = "";
            foreach (char c in estadoActual)
            {
                resultado += $" {c} ";
            }
            return resultado;
        }

        private void PintarImagen(int fallosActuales)
        {
            switch (fallosActuales)
            {
                case 0:
                    lblImagen.Image = null;
                    break;
                case 1:
                    lblImagen.Image = Properties.Resources.error1;
                    break;
                case 2:
                    lblImagen.Image = Properties.Resources.error2;
                    break;
                case 3:
                    lblImagen.Image = Properties.Resources.error3;
                    break;
                case 4:
                    lblImagen.Image = Properties.Resources.error4;
                    break;
                case 5:
                    lblImagen.Image = Properties.Resources.error5;
                    break;
                case 6:
                    lblImagen.Image = Properties.Resources.error6;
                    break;
                case 7:
                    lblImagen.Image = Properties.Resources.error7;
                    break;
                case 8:
                    lblImagen.Image = Properties.Resources.error8;
                    break;
                case 9:
                    lblImagen.Image = Properties.Resources.error9;
                    break;
                case 10:
                    lblImagen.Image = Properties.Resources.error10;
                    break;
                case 11:
                    lblImagen.Image = Properties.Resources.error11;
                    break;
                case 12:
                    break;
            }

        }

        private void MostrarFinPartida(bool resultado)
        {
            partidaActual.Resultado = resultado;
            partidaActual.tiempo = tiempo;
            FinPartida finPartida = new FinPartida(this, partidaActual);

            finPartida.ShowDialog();
        }

        public void ReiniciarPartida()
        {
            IniciarPartida();
            partidaActual.numIntentos = -1; //JE JE TRUKITO
        }
        private void ReproducirSonido(bool acertado)
        {
            if (acertado)
            {
                SoundPlayer player = new SoundPlayer(Properties.Resources.sonidoAcertar);
                player.Play();
            }
            else
            {
                SoundPlayer player = new SoundPlayer(Properties.Resources.sonidoFallar);
                player.Play();
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            bool encontrado = ComprobarLetra(txtUsuario.Text);
            txtUsuario.Text = "";
            partidaActual.numIntentos++;
            lblIntentos.Text = $"Intentos: {partidaActual.numIntentos}";
            txtUsuario.Focus();
            ReproducirSonido(encontrado);
        }
    }
}