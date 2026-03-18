using JugadoresNugetACL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace JugadoresNugetACL.Repositories
{
    public class RepositoryJugadores
    {
        private XDocument document;
        public RepositoryJugadores()
        {
            // PARA LEER UN RECURSO INCRUSTADO NECESITAMOS EL namespace DEL PROYECTO Y, 
            // SI ESTUVIERA EN UNA CARPETA, TAMBIEN EL NOMBRE DE LA CARPETA Y EL FILE NAME
            string resourceName = "JugadoresNugetACL.jugadores.xml";
            // LOS DATOS SE RECUPERAN MEDIANTE STREAM
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            // EL FICHERO XML SE ALMACENA EN DOCUMENT MEDIANTE LOAD
            this.document = XDocument.Load(stream);
        }

        public List<Jugador> GetJugadores()
        {
            var consulta = from datos in this.document.Descendants("jugador")
                           select datos;
            List<Jugador> jugadores = new List<Jugador>();
            foreach (var tag in consulta )
            {
                Jugador jugador = new Jugador();
                jugador.Numero = int.Parse(tag.Element("numero").Value);
                jugador.Nombre = tag.Element("nombre").Value;
                jugador.Posicion = tag.Element("posicion").Value;
                jugador.Edad = int.Parse(tag.Element("edad").Value);
                jugador.Imagen = tag.Element("imagen").Value;
                jugadores.Add(jugador);
            }
            return jugadores;
        }
    }
}
