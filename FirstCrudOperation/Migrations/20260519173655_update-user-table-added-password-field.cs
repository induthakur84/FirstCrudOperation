using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FirstCrudOperation.Migrations
{
    /// <inheritdoc />
    public partial class updateusertableaddedpasswordfield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "UsersA",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "UsersA");
        }
    }
}
