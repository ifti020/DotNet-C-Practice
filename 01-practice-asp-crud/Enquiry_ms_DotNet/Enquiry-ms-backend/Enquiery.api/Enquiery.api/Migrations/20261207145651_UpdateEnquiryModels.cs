using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Enquiery.api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEnquiryModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "isActive",
                table: "Services",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "createdDate",
                table: "Services",
                newName: "CreatedDate");

            migrationBuilder.RenameColumn(
                name: "city",
                table: "Masters",
                newName: "City");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Services",
                newName: "isActive");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Services",
                newName: "createdDate");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Masters",
                newName: "city");
        }
    }
}
