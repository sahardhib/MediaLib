using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediaLib.CatalogService.Migrations
{
    public partial class Init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Auteurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    Prenom = table.Column<string>(type: "TEXT", nullable: false),
                    Biographie = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auteurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Libelle = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Livres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titre = table.Column<string>(type: "TEXT", nullable: false),
                    ISBN = table.Column<string>(type: "TEXT", nullable: false),
                    Resume = table.Column<string>(type: "TEXT", nullable: true),
                    AnneePublication = table.Column<int>(type: "INTEGER", nullable: false),
                    NombreExemplaires = table.Column<int>(type: "INTEGER", nullable: false),
                    NombreDisponibles = table.Column<int>(type: "INTEGER", nullable: false),
                    CouvertureUrl = table.Column<string>(type: "TEXT", nullable: true),
                    DateAjout = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AuteurId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategorieId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Livres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Livres_Auteurs_AuteurId",
                        column: x => x.AuteurId,
                        principalTable: "Auteurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Livres_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 1, "Biographie de Victor Hugo.", "Hugo", "Victor" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 2, "Biographie de Albert Camus.", "Camus", "Albert" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 3, "Biographie de Émile Zola.", "Zola", "Émile" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 4, "Biographie de Marguerite Duras.", "Duras", "Marguerite" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 5, "Biographie de Jules Verne.", "Verne", "Jules" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 6, "Biographie de Gustave Flaubert.", "Flaubert", "Gustave" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 7, "Biographie de George Sand.", "Sand", "George" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 8, "Biographie de Honoré de Balzac.", "Balzac", "Honoré de" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 9, "Biographie de Marguerite Yourcenar.", "Yourcenar", "Marguerite" });

            migrationBuilder.InsertData(
                table: "Auteurs",
                columns: new[] { "Id", "Biographie", "Nom", "Prenom" },
                values: new object[] { 10, "Biographie de Antoine de Saint-Exupéry.", "Saint-Exupéry", "Antoine de" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Libelle" },
                values: new object[] { 1, "Roman" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Libelle" },
                values: new object[] { 2, "Science-fiction" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Libelle" },
                values: new object[] { 3, "Policier" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Libelle" },
                values: new object[] { 4, "Histoire" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Libelle" },
                values: new object[] { 5, "Jeunesse" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 1, 1951, 1, 1, null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000001", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°1" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 2, 1952, 2, 2, null, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000002", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°2" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 3, 1953, 3, 3, null, new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000003", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°3" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 4, 1954, 4, 4, null, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000004", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°4" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 5, 1955, 5, 5, null, new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000005", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°5" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 6, 1956, 6, 1, null, new DateTime(2024, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000006", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°6" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 7, 1957, 7, 2, null, new DateTime(2024, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000007", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°7" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 8, 1958, 8, 3, null, new DateTime(2024, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000008", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°8" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 9, 1959, 9, 4, null, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000009", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°9" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 10, 1960, 10, 5, null, new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000010", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°10" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 11, 1961, 1, 1, null, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000011", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°11" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 12, 1962, 2, 2, null, new DateTime(2024, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000012", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°12" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 13, 1963, 3, 3, null, new DateTime(2024, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000013", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°13" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 14, 1964, 4, 4, null, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000014", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°14" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 15, 1965, 5, 5, null, new DateTime(2024, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000015", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°15" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 16, 1966, 6, 1, null, new DateTime(2024, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000016", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°16" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 17, 1967, 7, 2, null, new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000017", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°17" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 18, 1968, 8, 3, null, new DateTime(2024, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000018", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°18" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 19, 1969, 9, 4, null, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000019", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°19" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 20, 1970, 10, 5, null, new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000020", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°20" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 21, 1971, 1, 1, null, new DateTime(2024, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000021", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°21" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 22, 1972, 2, 2, null, new DateTime(2024, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000022", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°22" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 23, 1973, 3, 3, null, new DateTime(2024, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000023", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°23" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 24, 1974, 4, 4, null, new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000024", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°24" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 25, 1975, 5, 5, null, new DateTime(2024, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000025", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°25" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 26, 1976, 6, 1, null, new DateTime(2024, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000026", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°26" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 27, 1977, 7, 2, null, new DateTime(2024, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000027", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°27" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 28, 1978, 8, 3, null, new DateTime(2024, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000028", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°28" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 29, 1979, 9, 4, null, new DateTime(2024, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000029", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°29" });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "AnneePublication", "AuteurId", "CategorieId", "CouvertureUrl", "DateAjout", "ISBN", "NombreDisponibles", "NombreExemplaires", "Resume", "Titre" },
                values: new object[] { 30, 1980, 10, 5, null, new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "9782000000030", 3, 3, "Résumé du livre de démonstration.", "Titre du livre n°30" });

            migrationBuilder.CreateIndex(
                name: "IX_Livres_AuteurId",
                table: "Livres",
                column: "AuteurId");

            migrationBuilder.CreateIndex(
                name: "IX_Livres_CategorieId",
                table: "Livres",
                column: "CategorieId");

            migrationBuilder.CreateIndex(
                name: "IX_Livres_ISBN",
                table: "Livres",
                column: "ISBN",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Livres");

            migrationBuilder.DropTable(
                name: "Auteurs");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
