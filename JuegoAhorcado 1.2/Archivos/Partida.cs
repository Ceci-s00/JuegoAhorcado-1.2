using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoAhorcado_1._2.Archivos
{
    public class Partida
    {
        public Palabra palabraPartida = ElegirPalabra();
        public bool Resultado;//Si es true victoria
        public int tiempo;
        public int aciertos;//La cantidad de letras acertadas por el usuario
        public int numIntentos;

        private static Palabra ElegirPalabra()
        {
            Random random = new Random();
            int palabraElegida = random.Next(10);

           return Gestion.Lista.ElementAt<Palabra>(palabraElegida);
        }
    }

}

