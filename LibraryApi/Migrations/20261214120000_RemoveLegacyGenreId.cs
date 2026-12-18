using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryApi.Migrations;

[DbContext(typeof(LibraryApi.Data.LibraryDbContext))]
[Migration("20261214120000_RemoveLegacyGenreId")]
public partial class RemoveLegacyGenreId : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "GenreId",
            table: "Books");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "GenreId",
            table: "Books",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }
}
