using System;
using System.Xml.Serialization;

namespace WebAppPoliMusicV4.Models
{
    /// <summary>
    /// Modelo que representa una canción devuelta por la Web API REST + XML.
    /// Debe tener la misma definición que la clase Song de la Web API.
    /// [XmlType("Song")] permite que el XmlSerializer reconozca el nodo raíz
    /// "ArrayOfSong" y los elementos "Song" que genera el servicio.
    /// </summary>
    [XmlType("Song")]
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
