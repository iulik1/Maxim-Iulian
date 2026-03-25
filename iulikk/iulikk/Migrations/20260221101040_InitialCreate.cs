using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace iulikk.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Angajati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenume = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CNP = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Functie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Salariu = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DataAngajarii = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Angajati", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorii",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descriere = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EsteActiva = table.Column<bool>(type: "bit", nullable: false),
                    Icoana = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorii", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Furnizori",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeFirma = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CodFiscal = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Adresa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EsteActiv = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Furnizori", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mese",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumarMasa = table.Column<int>(type: "int", nullable: false),
                    Capacitate = table.Column<int>(type: "int", nullable: false),
                    Zona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observatii = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mese", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descriere = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Pret = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    UnitateMasura = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EsteDisponibil = table.Column<bool>(type: "bit", nullable: false),
                    CalePoza = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Gramaj = table.Column<decimal>(type: "decimal(10,3)", nullable: true),
                    CategorieId = table.Column<int>(type: "int", nullable: false),
                    FurnizorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produse_Categorii_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categorii",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Produse_Furnizori_FurnizorId",
                        column: x => x.FurnizorId,
                        principalTable: "Furnizori",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comenzi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumarComanda = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DataComanda = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Reducere = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ModPlata = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Observatii = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MasaId = table.Column<int>(type: "int", nullable: false),
                    AngajatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comenzi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comenzi_Angajati_AngajatId",
                        column: x => x.AngajatId,
                        principalTable: "Angajati",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comenzi_Mese_MasaId",
                        column: x => x.MasaId,
                        principalTable: "Mese",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetaliiComenzi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cantitate = table.Column<int>(type: "int", nullable: false),
                    PretUnitar = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MentiuniSpeciale = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ComandaId = table.Column<int>(type: "int", nullable: false),
                    ProdusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetaliiComenzi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetaliiComenzi_Comenzi_ComandaId",
                        column: x => x.ComandaId,
                        principalTable: "Comenzi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetaliiComenzi_Produse_ProdusId",
                        column: x => x.ProdusId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Angajati_CNP",
                table: "Angajati",
                column: "CNP",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comenzi_AngajatId",
                table: "Comenzi",
                column: "AngajatId");

            migrationBuilder.CreateIndex(
                name: "IX_Comenzi_DataComanda",
                table: "Comenzi",
                column: "DataComanda");

            migrationBuilder.CreateIndex(
                name: "IX_Comenzi_MasaId",
                table: "Comenzi",
                column: "MasaId");

            migrationBuilder.CreateIndex(
                name: "IX_Comenzi_NumarComanda",
                table: "Comenzi",
                column: "NumarComanda",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comenzi_Status",
                table: "Comenzi",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DetaliiComenzi_ComandaId_ProdusId",
                table: "DetaliiComenzi",
                columns: new[] { "ComandaId", "ProdusId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetaliiComenzi_ProdusId",
                table: "DetaliiComenzi",
                column: "ProdusId");

            migrationBuilder.CreateIndex(
                name: "IX_Furnizori_CodFiscal",
                table: "Furnizori",
                column: "CodFiscal",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Furnizori_Email",
                table: "Furnizori",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mese_NumarMasa",
                table: "Mese",
                column: "NumarMasa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mese_NumarMasa_Zona",
                table: "Mese",
                columns: new[] { "NumarMasa", "Zona" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Produse_CategorieId",
                table: "Produse",
                column: "CategorieId");

            migrationBuilder.CreateIndex(
                name: "IX_Produse_FurnizorId",
                table: "Produse",
                column: "FurnizorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetaliiComenzi");

            migrationBuilder.DropTable(
                name: "Comenzi");

            migrationBuilder.DropTable(
                name: "Produse");

            migrationBuilder.DropTable(
                name: "Angajati");

            migrationBuilder.DropTable(
                name: "Mese");

            migrationBuilder.DropTable(
                name: "Categorii");

            migrationBuilder.DropTable(
                name: "Furnizori");
        }
    }
}
