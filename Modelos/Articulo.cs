using System.ComponentModel.DataAnnotations;

namespace tp2_BackEnd.Modelos
{
    public class Articulo
    {
        [Key]
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Marca { get; set; }
        public int Cantidad { get; set; }
    }
}