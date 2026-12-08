using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UMS.DAL.Migrations;

/// <inheritdoc />
public partial class _20261208130508_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "parents",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<int>(type: "int", nullable: false),
                ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TenantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_parents", x => x.Id);
                table.UniqueConstraint("AK_parents_TenantId_Id", x => new { x.TenantId, x.Id });
            });

        migrationBuilder.CreateTable(
            name: "students",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParentID = table.Column<int>(type: "int", nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<int>(type: "int", nullable: false),
                ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TenantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_students", x => x.Id);
                table.ForeignKey(
                    name: "FK_students_parents_TenantId_ParentID",
                    columns: x => new { x.TenantId, x.ParentID },
                    principalTable: "parents",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_students_TenantId_ParentID",
            table: "students",
            columns: new[] { "TenantId", "ParentID" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "students");

        migrationBuilder.DropTable(
            name: "parents");
    }
}
