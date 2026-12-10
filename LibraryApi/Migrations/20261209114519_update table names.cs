using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApi.Migrations;

/// <inheritdoc />
public partial class _20261209114519_updatetablenames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BookModelGenereModel");

        migrationBuilder.DropColumn(
            name: "AuthorName",
            table: "Books");

        migrationBuilder.RenameColumn(
            name: "GenereId",
            table: "Books",
            newName: "GenreId");

        migrationBuilder.CreateTable(
            name: "BookModelGenreModel",
            columns: table => new
            {
                BooksId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GenresId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookModelGenreModel", x => new { x.BooksId, x.GenresId });
                table.ForeignKey(
                    name: "FK_BookModelGenreModel_Books_BooksId",
                    column: x => x.BooksId,
                    principalTable: "Books",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookModelGenreModel_Generes_GenresId",
                    column: x => x.GenresId,
                    principalTable: "Generes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BookModelGenreModel_GenresId",
            table: "BookModelGenreModel",
            column: "GenresId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BookModelGenreModel");

        migrationBuilder.RenameColumn(
            name: "GenreId",
            table: "Books",
            newName: "GenereId");

        migrationBuilder.AddColumn<string>(
            name: "AuthorName",
            table: "Books",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "BookModelGenereModel",
            columns: table => new
            {
                BooksId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GeneresId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookModelGenereModel", x => new { x.BooksId, x.GeneresId });
                table.ForeignKey(
                    name: "FK_BookModelGenereModel_Books_BooksId",
                    column: x => x.BooksId,
                    principalTable: "Books",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookModelGenereModel_Generes_GeneresId",
                    column: x => x.GeneresId,
                    principalTable: "Generes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BookModelGenereModel_GeneresId",
            table: "BookModelGenereModel",
            column: "GeneresId");
    }
}
