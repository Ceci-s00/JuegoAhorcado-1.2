using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace JuegoAhorcado_1._2.Archivos
{
   public class Gestion
    {
        public static List<Palabra> Lista { get; set; } = new List<Palabra>();     // Lista con todas las partidas registradas
        public static List<Partida> Historial { get; private set; } = new List<Partida>();

        // Rutas de almacenamiento
        private static  string archivoPartidas = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "partidas.json");
        private static  string archivoTasaAcierto = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasaAcierto.json");

        /// <summary>
        /// Carga las partidas desde el archivo JSON.
        /// </summary>
        public static void Cargar()
        {
            if (File.Exists(archivoPartidas))
            {
                string contenido = File.ReadAllText(archivoPartidas);
                Historial = JsonConvert.DeserializeObject<List<Partida>>(contenido) ?? new List<Partida>();
            }
        }

        /// <summary>
        /// Guarda el historial actual en el archivo JSON.
        /// </summary>
        public static void Guardar()
        {
            string contenido = JsonConvert.SerializeObject(Historial, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(archivoPartidas, contenido);
        }

        /// <summary>
        /// Añade una nueva partida al historial y actualiza el archivo.
        /// </summary>
        public static void Registrar(Partida partida)
        {
            Cargar();
            Historial.Add(partida);
            Guardar();
        }

   public static void GenerarTasaAciertos()
     {
       Cargar();
        if (Historial.Count > 0)
        {
                int totalAciertos = Historial.Sum(p => p.aciertos);
                int totalIntentos = Historial.Sum(p => p.numIntentos);

                double tasa = (double)totalAciertos / totalIntentos;
                string tasaTexto = $"{tasa * 100:F2}%"; 
                string contenido = JsonConvert.SerializeObject(tasaTexto);
                File.WriteAllText(archivoTasaAcierto, contenido);
        }
        }


        /// <summary>
        /// Método para agregar las palabras
        /// </summary>
        public static void GenerarPalabras()
        {
            Lista = new List<Palabra>
            {
                new Palabra { Texto = "sol", Pista = "Es una estrella que nos da luz y calor" },
                new Palabra { Texto = "luna", Pista = "Se ve en el cielo por la noche" },
                new Palabra { Texto = "rio", Pista = "Corriente natural de agua que desemboca en el mar" },
                new Palabra { Texto = "montaña", Pista = "Elevación natural del terreno" },
                new Palabra { Texto = "coche", Pista = "Vehículo que se usa para desplazarse" },
                new Palabra { Texto = "puerta", Pista = "Sirve para entrar o salir de un lugar" },
                new Palabra { Texto = "ventana", Pista = "Permite ver hacia afuera y dejar pasar la luz" },
                new Palabra { Texto = "perro", Pista = "Animal doméstico considerado el mejor amigo del hombre" },
                new Palabra { Texto = "libro", Pista = "Objeto que contiene páginas con texto o imágenes" },
                new Palabra { Texto = "musica", Pista = "Arte de combinar sonidos de manera armoniosa" }
            };
        }


    }
}
