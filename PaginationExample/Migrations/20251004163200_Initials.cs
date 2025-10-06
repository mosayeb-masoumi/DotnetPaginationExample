using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaginationExample.Migrations
{
    /// <inheritdoc />
    public partial class Initials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Jobs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "user1@example.com", "User 1" },
                    { 2, "user2@example.com", "User 2" },
                    { 3, "user3@example.com", "User 3" },
                    { 4, "user4@example.com", "User 4" },
                    { 5, "user5@example.com", "User 5" },
                    { 6, "user6@example.com", "User 6" },
                    { 7, "user7@example.com", "User 7" },
                    { 8, "user8@example.com", "User 8" },
                    { 9, "user9@example.com", "User 9" },
                    { 10, "user10@example.com", "User 10" }
                });

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "Id", "Salary", "Title", "UserId" },
                values: new object[,]
                {
                    { 1, 1500m, "Job 1 for User 1", 1 },
                    { 2, 2000m, "Job 2 for User 1", 1 },
                    { 3, 2500m, "Job 3 for User 1", 1 },
                    { 4, 1500m, "Job 1 for User 2", 2 },
                    { 5, 2000m, "Job 2 for User 2", 2 },
                    { 6, 2500m, "Job 3 for User 2", 2 },
                    { 7, 1500m, "Job 1 for User 3", 3 },
                    { 8, 2000m, "Job 2 for User 3", 3 },
                    { 9, 2500m, "Job 3 for User 3", 3 },
                    { 10, 1500m, "Job 1 for User 4", 4 },
                    { 11, 2000m, "Job 2 for User 4", 4 },
                    { 12, 2500m, "Job 3 for User 4", 4 },
                    { 13, 1500m, "Job 1 for User 5", 5 },
                    { 14, 2000m, "Job 2 for User 5", 5 },
                    { 15, 2500m, "Job 3 for User 5", 5 },
                    { 16, 1500m, "Job 1 for User 6", 6 },
                    { 17, 2000m, "Job 2 for User 6", 6 },
                    { 18, 2500m, "Job 3 for User 6", 6 },
                    { 19, 1500m, "Job 1 for User 7", 7 },
                    { 20, 2000m, "Job 2 for User 7", 7 },
                    { 21, 2500m, "Job 3 for User 7", 7 },
                    { 22, 1500m, "Job 1 for User 8", 8 },
                    { 23, 2000m, "Job 2 for User 8", 8 },
                    { 24, 2500m, "Job 3 for User 8", 8 },
                    { 25, 1500m, "Job 1 for User 9", 9 },
                    { 26, 2000m, "Job 2 for User 9", 9 },
                    { 27, 2500m, "Job 3 for User 9", 9 },
                    { 28, 1500m, "Job 1 for User 10", 10 },
                    { 29, 2000m, "Job 2 for User 10", 10 },
                    { 30, 2500m, "Job 3 for User 10", 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_UserId",
                table: "Jobs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
