

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APICatalogo.Models
{
    [Table("Categorias")] 
    public class Categoria
    {

        [Key]
        public int CategoriaId { get; set; }

        [Required]
        [StringLength(80)]
        public string? Nome{ get; set; }

        [Required]
        [StringLength(300)]
        public string? ImagemUrl{ get; set; }


        // Uma categoria pode conter varios produtos, ou seja, uma coleção de produtos.
        public ICollection<Produto> Produtos{ get; set; } //"Eu preciso de uma [coleção = List, Dictionary, etc..] de produtos, mas não me importo qual tipo específico"
        

        public Categoria()
            => Produtos = new List<Produto>(); // Inicializa a coleção de produtos para evitar exceção null reference
    }
}
