using System.ComponentModel.DataAnnotations.Schema;

namespace DaneDivipola.Models
{
    [Table("LUGAR")]
    public class Lugar
    {
        public int Id { get; set; }
        public Dominio? Dominio { get; set; }
        public bool Estado { get; set; }
        public string? TipoLugar { get; set; }
        public Lugar? Depende {  get; set; }
        public string? LugarDescripcion { get; set; }

        [NotMapped]
        public int TotalCount { get; set; }
    }
}
