using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;
  

namespace CINEE.Models
{
    public class Calificacion
    {
        public int Id { get; set; }

        [Required]
        public int PeliculaId { get; set; }

        public Pelicula? Pelicula { get; set; }

        [Range(1, 5)]
        public int Puntuacion { get; set; }

        public DateTime Fecha { get; set; }
     
        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }


}
}
