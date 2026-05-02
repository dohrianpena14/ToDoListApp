using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Models
{
    public class Tarea
    {
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public string Estado { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaLimite { get; set; }

        public string UserId { get; set; }
    }
}