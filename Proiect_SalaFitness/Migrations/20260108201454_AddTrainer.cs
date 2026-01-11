using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_SalaFitness.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TrainerID",
                table: "ClassSession",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Trainer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainer", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClassSession_TrainerID",
                table: "ClassSession",
                column: "TrainerID");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSession_Trainer_TrainerID",
                table: "ClassSession",
                column: "TrainerID",
                principalTable: "Trainer",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSession_Trainer_TrainerID",
                table: "ClassSession");

            migrationBuilder.DropTable(
                name: "Trainer");

            migrationBuilder.DropIndex(
                name: "IX_ClassSession_TrainerID",
                table: "ClassSession");

            migrationBuilder.DropColumn(
                name: "TrainerID",
                table: "ClassSession");
        }
    }
}
