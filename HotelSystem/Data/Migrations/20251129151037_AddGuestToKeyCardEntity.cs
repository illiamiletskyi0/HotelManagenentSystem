using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestToKeyCardEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuestId",
                table: "KeyCards",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 1,
                column: "GuestId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 2,
                column: "GuestId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 3,
                column: "GuestId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 4,
                column: "GuestId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_KeyCards_GuestId",
                table: "KeyCards",
                column: "GuestId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyCards_Guests_GuestId",
                table: "KeyCards",
                column: "GuestId",
                principalTable: "Guests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyCards_Guests_GuestId",
                table: "KeyCards");

            migrationBuilder.DropIndex(
                name: "IX_KeyCards_GuestId",
                table: "KeyCards");

            migrationBuilder.DropColumn(
                name: "GuestId",
                table: "KeyCards");
        }
    }
}
