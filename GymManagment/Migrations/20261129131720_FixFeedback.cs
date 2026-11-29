using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace GymManagment.Migrations
{
    /// <inheritdoc />
    public partial class FixFeedback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
        name: "CreatedAt",
        table: "Trainers");

            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                table: "Trainers",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            // 1. فك الـ Index والـ Check Constraint بالأسماء الفعلية في SQL Server
            migrationBuilder.DropIndex(name: "IX_Trainers_Email", table: "Trainers");
            migrationBuilder.DropIndex(name: "IX_Members_Email", table: "Members");
            migrationBuilder.DropCheckConstraint(name: "CK_GymUser_Email1", table: "Trainers");
            migrationBuilder.DropCheckConstraint(name: "CK_GymUser_Email", table: "Members");

            // 2. تعديل نوع وطول Email
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Trainers",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Members",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            // 3. إعادة الـ Index والـ Check Constraint بعد التعديل
            migrationBuilder.CreateIndex(
                name: "IX_Trainers_Email",
                table: "Trainers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_Email",
                table: "Members",
                column: "Email",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_GymUser_Email1",
                table: "Trainers",
                sql: "Email LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_GymUser_Email",
                table: "Members",
                sql: "Email LIKE '_%@_%._%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                table: "Trainers",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Trainers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Trainers",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Members",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100);
        }
    }
}
