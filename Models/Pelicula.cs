using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CINEE.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Sinopsis { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Director { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Genero { get; set; } = string.Empty;

        [Required]
        public string PosterUrl { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relación 1:N con Calificaciones
        public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();

    }
}

