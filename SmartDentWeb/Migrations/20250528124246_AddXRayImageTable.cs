using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartDentWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddXRayImageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "XRayImages",
                columns: table => new
                {
                    XRayImageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    OriginalImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcessedImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SegmentedImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetectedDiseases = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XRayImages", x => x.XRayImageID);
                    table.ForeignKey(
                        name: "FK_XRayImages_Patients_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patients",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_XRayImages_PatientID",
                table: "XRayImages",
                column: "PatientID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "XRayImages");
        }
    }
}
