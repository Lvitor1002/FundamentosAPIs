using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICatalogo.Migrations
{
    /// <inheritdoc />
    public partial class PopulaTabelaProduto2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql(@"INSERT INTO Produtos (Nome, Descricao, Preco, ImagemUrl, Estoque, DataCadastro, CategoriaId) 
                                    VALUES ('Doce', 'Doce de Leite', 8.99, 'doce.jpg', 20, NOW(), 2)");

            mb.Sql(@"INSERT INTO Produtos (Nome, Descricao, Preco, ImagemUrl, Estoque, DataCadastro, CategoriaId) 
                                    VALUES ('Coca litro', '1 litro', 6.99, 'coca.jpg', 12, NOW(), 3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
            => mb.Sql("DELETE FROM Produtos");
    }
}
