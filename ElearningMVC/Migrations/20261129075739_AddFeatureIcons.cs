using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddFeatureIcons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FeatureIcons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureIcons", x => x.Id);
                });

            migrationBuilder.AddColumn<int>(
                name: "FeatureIconId",
                table: "FeatureCards",
                type: "int",
                nullable: true);

            // The former built-in presets become the first icons of the library
            // (their images ship in wwwroot/img/icons), and existing cards keep their icon.
            (string File, string Name, string OldClass)[] presets =
            [
                ("graduation-cap", "Məzun papağı", "fa-graduation-cap"),
                ("globe", "Qlobus", "fa-globe"),
                ("home", "Ev", "fa-home"),
                ("book-open", "Açıq kitab", "fa-book-open"),
                ("award", "Mükafat", "fa-award"),
                ("clock", "Saat", "fa-clock"),
                ("star", "Ulduz", "fa-star"),
                ("laptop-code", "Kompüter", "fa-laptop-code"),
                ("users", "İnsanlar", "fa-users"),
                ("certificate", "Sertifikat", "fa-certificate"),
                ("check-circle", "Təsdiq", "fa-check-circle"),
                ("lightbulb", "Lampa", "fa-lightbulb")
            ];

            foreach (var (file, name, oldClass) in presets)
            {
                var url = $"img/icons/{file}.svg";
                migrationBuilder.Sql(
                    $"INSERT INTO FeatureIcons (Name, ImageUrl, CreatedAt) VALUES (N'{name}', N'{url}', SYSUTCDATETIME());");
                migrationBuilder.Sql(
                    $"UPDATE FeatureCards SET FeatureIconId = (SELECT TOP 1 Id FROM FeatureIcons WHERE ImageUrl = N'{url}') WHERE IconClass = N'{oldClass}';");
            }

            migrationBuilder.DropColumn(
                name: "IconClass",
                table: "FeatureCards");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureCards_FeatureIconId",
                table: "FeatureCards",
                column: "FeatureIconId");

            migrationBuilder.AddForeignKey(
                name: "FK_FeatureCards_FeatureIcons_FeatureIconId",
                table: "FeatureCards",
                column: "FeatureIconId",
                principalTable: "FeatureIcons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeatureCards_FeatureIcons_FeatureIconId",
                table: "FeatureCards");

            migrationBuilder.DropTable(
                name: "FeatureIcons");

            migrationBuilder.DropIndex(
                name: "IX_FeatureCards_FeatureIconId",
                table: "FeatureCards");

            migrationBuilder.DropColumn(
                name: "FeatureIconId",
                table: "FeatureCards");

            migrationBuilder.AddColumn<string>(
                name: "IconClass",
                table: "FeatureCards",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
