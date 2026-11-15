using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

// Migration draft to be reviewed by database owner (teammate A).
public partial class AddStripeCheckoutAndEventReceipts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CheckoutId",
            table: "Orders",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: Guid.Empty);

        // Every historical order gets a different checkout identifier before
        // enforcing the buyer-scoped uniqueness constraint.
        migrationBuilder.Sql("""
            UPDATE [Orders]
            SET [CheckoutId] = NEWID()
            WHERE [CheckoutId] = '00000000-0000-0000-0000-000000000000';
            """);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_BuyerId_CheckoutId",
            table: "Orders",
            columns: new[] { "BuyerId", "CheckoutId" },
            unique: true);

        migrationBuilder.CreateTable(
            name: "StripeProcessedEvents",
            columns: table => new
            {
                Id = table.Column<string>(
                    type: "nvarchar(255)", maxLength: 255, nullable: false),
                ProcessedAtUtc = table.Column<DateTime>(
                    type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StripeProcessedEvents", x => x.Id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "StripeProcessedEvents");
        migrationBuilder.DropIndex(
            name: "IX_Orders_BuyerId_CheckoutId",
            table: "Orders");
        migrationBuilder.DropColumn(name: "CheckoutId", table: "Orders");
    }
}
