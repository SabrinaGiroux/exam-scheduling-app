using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

// This migration defines a many-to-many relationship between two tables in your database: Exams and Resources. 
//The migration creates a join table named ExamResource, which links exams to the resources that are assigned to them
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
