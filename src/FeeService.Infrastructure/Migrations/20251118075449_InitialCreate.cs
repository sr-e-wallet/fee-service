using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "commission_rules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    stakeholders = table.Column<string>(type: "jsonb", nullable: false),
                    distribution_formula = table.Column<string>(type: "jsonb", nullable: false),
                    effective_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    effective_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_commission_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fee_rules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    rule_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    target_entity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    conditions = table.Column<string>(type: "jsonb", nullable: false),
                    calculation_logic = table.Column<string>(type: "jsonb", nullable: false),
                    effective_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    effective_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fee_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fee_calculations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    transaction_amount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    calculated_fee = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    fee_breakdown = table.Column<string>(type: "jsonb", nullable: false),
                    applied_rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    calculation_timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fee_calculations", x => x.id);
                    table.ForeignKey(
                        name: "FK_fee_calculations_fee_rules_applied_rule_id",
                        column: x => x.applied_rule_id,
                        principalTable: "fee_rules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_commission_rules_is_active",
                table: "commission_rules",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_fee_calculations_applied_rule_id",
                table: "fee_calculations",
                column: "applied_rule_id");

            migrationBuilder.CreateIndex(
                name: "IX_fee_calculations_calculation_timestamp",
                table: "fee_calculations",
                column: "calculation_timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_fee_calculations_transaction_id",
                table: "fee_calculations",
                column: "transaction_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fee_rules_effective_from_effective_to",
                table: "fee_rules",
                columns: new[] { "effective_from", "effective_to" });

            migrationBuilder.CreateIndex(
                name: "IX_fee_rules_is_active",
                table: "fee_rules",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_fee_rules_rule_type",
                table: "fee_rules",
                column: "rule_type");

            migrationBuilder.CreateIndex(
                name: "IX_fee_rules_target_entity",
                table: "fee_rules",
                column: "target_entity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "commission_rules");

            migrationBuilder.DropTable(
                name: "fee_calculations");

            migrationBuilder.DropTable(
                name: "fee_rules");
        }
    }
}
