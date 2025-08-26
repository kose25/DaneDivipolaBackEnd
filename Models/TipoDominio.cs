using System.ComponentModel.DataAnnotations.Schema;

namespace DaneDivipola.Models
{
    [Table("TIPODOMINIO")]
    public class TipoDominio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion {  get; set; }
        public bool Estado { get; set; }
        [NotMapped]
        public int TotalCount { get; set; }
    }
}
