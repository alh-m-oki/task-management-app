using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagementApp.Migrations
{
    /// <inheritdoc />
    public partial class ChangeStatusDataTypeToEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE ""ToDoTask""
                ALTER COLUMN ""Status"" TYPE integer
                USING CASE
                    WHEN ""Status"" = '未着手' THEN 0
                    WHEN ""Status"" = '進行中' THEN 1
                    WHEN ""Status"" = '完了' THEN 2
                    ELSE 0
                END;");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "ToDoTask",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ToDoTask",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
