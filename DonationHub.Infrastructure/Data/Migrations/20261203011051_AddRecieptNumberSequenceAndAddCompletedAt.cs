using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DonationHub.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRecieptNumberSequenceAndAddCompletedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "Donations",
                newName: "CompletedAt");

            migrationBuilder.CreateSequence(
                name: "ReceiptNumberSeq");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropSequence(
                name: "ReceiptNumberSeq");

            migrationBuilder.RenameColumn(
                name: "CompletedAt",
                table: "Donations",
                newName: "EndDate");
        }
    }
}
