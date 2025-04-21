using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exambooking.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddExamResourceRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExamResource",
                columns: table => new
                {
                    AssignedExamsExamID = table.Column<int>(type: "integer", nullable: false),
                    ProvidedResourcesResourceID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamResource", x => new { x.AssignedExamsExamID, x.ProvidedResourcesResourceID });
                    table.ForeignKey(
                        name: "FK_ExamResource_Exams_AssignedExamsExamID",
                        column: x => x.AssignedExamsExamID,
                        principalTable: "Exams",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamResource_Resources_ProvidedResourcesResourceID",
                        column: x => x.ProvidedResourcesResourceID,
                        principalTable: "Resources",
                        principalColumn: "ResourceID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExamResource_ProvidedResourcesResourceID",
                table: "ExamResource",
                column: "ProvidedResourcesResourceID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamResource");
        }
    }
}
