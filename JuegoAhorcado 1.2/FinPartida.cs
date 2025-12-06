using JuegoAhorcado_1._2.Archivos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoAhorcado_1._2
{
    public partial class FinPartida : Form
    {
        private static FormPrincipal form;
        public FinPartida(FormPrincipal formPrincipal,Partida partidaActual)
        {
            InitializeComponent();
            Gestion.Registrar(partidaActual);
            Gestion.GenerarTasaAciertos();
            form = formPrincipal;

            if (partidaActual.Resultado)
            {
                lblResultado.Text = $"¡¡¡HAS GANADO!!!{Environment.NewLine} REINICIA PARA SEGUIR JUGANDO";
            }
            else
            {
                lblResultado.Text = $"HAS PERDIDO :'({Environment.NewLine} REINICIA PARA SEGUIR JUGANDO";
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
          
            if (form != null)
            {
                form.ReiniciarPartida();
            }
            this.Close();
        }
    }
}
