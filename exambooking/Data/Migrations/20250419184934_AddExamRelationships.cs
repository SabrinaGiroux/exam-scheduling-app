using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

// This migratoin does:
//Replace the old join table ExamUser with name: ExamStudent
// Add a new TeacherId foreign key to the Exams table to link each exam to a teacher (1-to-many)
// Recreate proper indexes and foreign key constraints for EF Core navigation.

namespace exambooking.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddExamRelationships : Migration
    {
        /// <inheritdoc />
        /// 
        // Drop ExamUser table, and rename and replace it with this table: ExamStudent
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamUser");

            // Add TeacherId column to Exam table
            migrationBuilder.AddColumn<int>(
                name: "TeacherId",
                table: "Exams",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // create a new many-to-many table
            migrationBuilder.CreateTable(
                name: "ExamStudent",
                columns: table => new
                {
                    AttendeesUserID = table.Column<int>(type: "integer", nullable: false),
                    ParticipatingExamsExamID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamStudent", x => new { x.AttendeesUserID, x.ParticipatingExamsExamID });
                    table.ForeignKey(
                        name: "FK_ExamStudent_Exams_ParticipatingExamsExamID",
                        column: x => x.ParticipatingExamsExamID,
                        principalTable: "Exams",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamStudent_Users_AttendeesUserID",
                        column: x => x.AttendeesUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            //Create indexes and set up foreign keys
            migrationBuilder.CreateIndex(
                name: "IX_Exams_TeacherId",
                table: "Exams",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamStudent_ParticipatingExamsExamID",
                table: "ExamStudent",
                column: "ParticipatingExamsExamID");

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_Users_TeacherId",
                table: "Exams",
                column: "TeacherId",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        // Drops ExamStudent
        // Removes the TeacherId column from Exams
        // Re creates the original ExamUser join table as it was before
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exams_Users_TeacherId",
                table: "Exams");

            migrationBuilder.DropTable(
                name: "ExamStudent");

            migrationBuilder.DropIndex(
                name: "IX_Exams_TeacherId",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "Exams");

            migrationBuilder.CreateTable(
                name: "ExamUser",
                columns: table => new
                {
                    AttendeesUserID = table.Column<int>(type: "integer", nullable: false),
                    ParticipatingExamsExamID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamUser", x => new { x.AttendeesUserID, x.ParticipatingExamsExamID });
                    table.ForeignKey(
                        name: "FK_ExamUser_Exams_ParticipatingExamsExamID",
                        column: x => x.ParticipatingExamsExamID,
                        principalTable: "Exams",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamUser_Users_AttendeesUserID",
                        column: x => x.AttendeesUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExamUser_ParticipatingExamsExamID",
                table: "ExamUser",
                column: "ParticipatingExamsExamID");
        }
    }
}
