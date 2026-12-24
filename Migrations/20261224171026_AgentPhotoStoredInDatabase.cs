using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApartamentosRenta.Migrations
{
    /// <inheritdoc />
    public partial class AgentPhotoStoredInDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                migrationBuilder.Sql("""
                    CREATE TABLE IF NOT EXISTS "AgenteFotos" (
                        "AgenteId" integer NOT NULL,
                        "Data" bytea NOT NULL,
                        "ContentType" character varying(80) NOT NULL,
                        "UpdatedAt" timestamp with time zone NOT NULL,
                        CONSTRAINT "PK_AgenteFotos" PRIMARY KEY ("AgenteId"),
                        CONSTRAINT "FK_AgenteFotos_Agentes_AgenteId" FOREIGN KEY ("AgenteId")
                            REFERENCES "Agentes" ("Id") ON DELETE CASCADE
                    );
                    """);
                return;
            }

            migrationBuilder.CreateTable(
                name: "AgenteFotos",
                columns: table => new
                {
                    AgenteId = table.Column<int>(type: "INTEGER", nullable: false),
                    Data = table.Column<byte[]>(type: "BLOB", nullable: false),
                    ContentType = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgenteFotos", x => x.AgenteId);
                    table.ForeignKey(
                        name: "FK_AgenteFotos_Agentes_AgenteId",
                        column: x => x.AgenteId,
                        principalTable: "Agentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgenteFotos");
        }
    }
}