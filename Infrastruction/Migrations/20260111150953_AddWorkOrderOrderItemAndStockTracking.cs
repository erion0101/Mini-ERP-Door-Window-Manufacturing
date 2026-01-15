using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastruction.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderOrderItemAndStockTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrderItemId",
                table: "WorkOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkOrderId",
                table: "StockTransactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_OrderItemId",
                table: "WorkOrders",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransactions_WorkOrderId",
                table: "StockTransactions",
                column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransactions_WorkOrders_WorkOrderId",
                table: "StockTransactions",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_OrderItems_OrderItemId",
                table: "WorkOrders",
                column: "OrderItemId",
                principalTable: "OrderItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTransactions_WorkOrders_WorkOrderId",
                table: "StockTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_OrderItems_OrderItemId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_OrderItemId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_StockTransactions_WorkOrderId",
                table: "StockTransactions");

            migrationBuilder.DropColumn(
                name: "OrderItemId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "WorkOrderId",
                table: "StockTransactions");
        }
    }
}
