using System.ComponentModel.DataAnnotations.Schema;

namespace DaneDivipola.Models
{
    [Table("DOMINIO")]
    public class Dominio
    {
        public int Id { get; set; }
        public string Codigo {  get; set; }
        public string? Abreviatura { get; set; }
        public string? Descipcion {  get; set; }
        public TipoDominio TipoDominio { get; set; }
        public bool Estado { get; set; }
        [NotMapped]
        public int TotalCount { get; set; }
    }
}
