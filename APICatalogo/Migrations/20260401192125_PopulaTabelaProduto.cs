using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICatalogo.Migrations
{
    /// <inheritdoc />
    public partial class PopulaTabelaProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql(@"INSERT INTO Produtos (Nome, Descricao, Preco, ImagemUrl, Estoque, DataCadastro, CategoriaId) 
                                    VALUES ('Camiseta', 'Camiseta de algodão', 29.99, 'camiseta.jpg', 100, NOW(), 1)");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
            =>mb.Sql("DELETE FROM Produtos");
    }
}
