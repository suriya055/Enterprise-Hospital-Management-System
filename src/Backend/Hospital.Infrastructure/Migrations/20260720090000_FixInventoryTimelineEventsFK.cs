using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Infrastructure.Migrations;

/// <inheritdoc />
public partial class FixInventoryTimelineEventsFK : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "InventoryItemId",
            schema: "inventory",
            table: "inventory_timeline_events",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "PurchaseOrderId",
            schema: "inventory",
            table: "inventory_timeline_events",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_inventory_timeline_events_InventoryItemId_OccurredAt",
            schema: "inventory",
            table: "inventory_timeline_events",
            columns: new[] { "InventoryItemId", "OccurredAt" });

        migrationBuilder.CreateIndex(
            name: "IX_inventory_timeline_events_PurchaseOrderId_OccurredAt",
            schema: "inventory",
            table: "inventory_timeline_events",
            columns: new[] { "PurchaseOrderId", "OccurredAt" });

        migrationBuilder.AddForeignKey(
            name: "FK_inventory_timeline_events_inventory_items_InventoryItemId",
            schema: "inventory",
            table: "inventory_timeline_events",
            column: "InventoryItemId",
            principalSchema: "inventory",
            principalTable: "inventory_items",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_inventory_timeline_events_purchase_orders_PurchaseOrderId",
            schema: "inventory",
            table: "inventory_timeline_events",
            column: "PurchaseOrderId",
            principalSchema: "inventory",
            principalTable: "purchase_orders",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_inventory_timeline_events_inventory_items_InventoryItemId",
            schema: "inventory",
            table: "inventory_timeline_events");

        migrationBuilder.DropForeignKey(
            name: "FK_inventory_timeline_events_purchase_orders_PurchaseOrderId",
            schema: "inventory",
            table: "inventory_timeline_events");

        migrationBuilder.DropIndex(
            name: "IX_inventory_timeline_events_InventoryItemId_OccurredAt",
            schema: "inventory",
            table: "inventory_timeline_events");

        migrationBuilder.DropIndex(
            name: "IX_inventory_timeline_events_PurchaseOrderId_OccurredAt",
            schema: "inventory",
            table: "inventory_timeline_events");

        migrationBuilder.DropColumn(
            name: "InventoryItemId",
            schema: "inventory",
            table: "inventory_timeline_events");

        migrationBuilder.DropColumn(
            name: "PurchaseOrderId",
            schema: "inventory",
            table: "inventory_timeline_events");
    }
}
