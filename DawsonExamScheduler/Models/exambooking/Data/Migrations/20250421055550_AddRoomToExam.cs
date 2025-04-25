using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exambooking.Data.Migrations
{
    /// <inheritdoc />

    // modifies the foreign key column in the Exams table that represents the exam room. 
    // Specifically, it renames the column from ExaminationRoomResourceID to RoomId, and updates the foreign key constraint and index accordingly.
    public partial class AddRoomToExam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exams_Resources_ExaminationRoomResourceID",
                table: "Exams");

            migrationBuilder.RenameColumn(
                name: "ExaminationRoomResourceID",
                table: "Exams",
                newName: "RoomId");

            migrationBuilder.RenameIndex(
                name: "IX_Exams_ExaminationRoomResourceID",
                table: "Exams",
                newName: "IX_Exams_RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_Resources_RoomId",
                table: "Exams",
                column: "RoomId",
                principalTable: "Resources",
                principalColumn: "ResourceID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exams_Resources_RoomId",
                table: "Exams");

            migrationBuilder.RenameColumn(
                name: "RoomId",
                table: "Exams",
                newName: "ExaminationRoomResourceID");

            migrationBuilder.RenameIndex(
                name: "IX_Exams_RoomId",
                table: "Exams",
                newName: "IX_Exams_ExaminationRoomResourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_Resources_ExaminationRoomResourceID",
                table: "Exams",
                column: "ExaminationRoomResourceID",
                principalTable: "Resources",
                principalColumn: "ResourceID");
        }
    }
}
