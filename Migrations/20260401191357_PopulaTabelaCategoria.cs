using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICatalogo.Migrations
{
    /// <inheritdoc />
    public partial class PopulaTabelaCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql(@"INSERT INTO Categorias(Nome, ImagemUrl) 
                                VALUES ('Roupas', 'camiseta.jpg')"
            );

            mb.Sql(@"INSERT INTO Categorias(Nome, ImagemUrl) 
                                VALUES ('Sobremesas', 'lanche.jpg')"
            );

            mb.Sql(@"INSERT INTO Categorias(Nome, ImagemUrl) 
                                VALUES ('Bebidas', 'bebida.jpg')"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
            =>mb.Sql("DELETE FROM Categoria");
        
    }
}
