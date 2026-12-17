using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RentProductVARedisCacheQoshildi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "deposit_amount",
                table: "products",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_rentable",
                table: "products",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "max_rent_period",
                table: "products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "min_rent_period",
                table: "products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "rent_price",
                table: "products",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "rent_unit",
                table: "products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "rentable_quantity",
                table: "products",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(@"
    ALTER TABLE payments ALTER COLUMN payment_method DROP DEFAULT;

    ALTER TABLE payments
    ALTER COLUMN payment_method TYPE integer
    USING CASE payment_method
        WHEN 'Cash' THEN 1
        WHEN 'CardTransfer' THEN 2
        ELSE 1
    END;
");

            migrationBuilder.CreateTable(
                name: "rental_orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    company_branch_id = table.Column<int>(type: "integer", nullable: false),
                    start_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    returned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    rent_total = table.Column<decimal>(type: "numeric", nullable: false),
                    deposit_total = table.Column<decimal>(type: "numeric", nullable: false),
                    delivery_fee = table.Column<decimal>(type: "numeric", nullable: false),
                    distance_km = table.Column<double>(type: "double precision", nullable: false),
                    damage_fee = table.Column<decimal>(type: "numeric", nullable: false),
                    return_condition = table.Column<string>(type: "text", nullable: true),
                    delivery_address = table.Column<string>(type: "text", nullable: true),
                    delivery_latitude = table.Column<double>(type: "double precision", nullable: true),
                    delivery_longitude = table.Column<double>(type: "double precision", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    curier_profile_id = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rental_orders", x => x.id);
                    table.ForeignKey(
                        name: "fk_rental_orders_company_branches_company_branch_id",
                        column: x => x.company_branch_id,
                        principalTable: "company_branches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_rental_orders_curier_profiles_curier_profile_id",
                        column: x => x.curier_profile_id,
                        principalTable: "curier_profiles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_rental_orders_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rental_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rental_order_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric", nullable: false),
                    unit = table.Column<int>(type: "integer", nullable: false),
                    periods = table.Column<int>(type: "integer", nullable: false),
                    deposit_per_unit = table.Column<decimal>(type: "numeric", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rental_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_rental_items_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_rental_items_rental_orders_rental_order_id",
                        column: x => x.rental_order_id,
                        principalTable: "rental_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_rental_items_product_id",
                table: "rental_items",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_rental_items_rental_order_id",
                table: "rental_items",
                column: "rental_order_id");

            migrationBuilder.CreateIndex(
                name: "ix_rental_orders_company_branch_id",
                table: "rental_orders",
                column: "company_branch_id");

            migrationBuilder.CreateIndex(
                name: "ix_rental_orders_curier_profile_id",
                table: "rental_orders",
                column: "curier_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_rental_orders_user_id",
                table: "rental_orders",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rental_items");

            migrationBuilder.DropTable(
                name: "rental_orders");

            migrationBuilder.DropColumn(
                name: "deposit_amount",
                table: "products");

            migrationBuilder.DropColumn(
                name: "is_rentable",
                table: "products");

            migrationBuilder.DropColumn(
                name: "max_rent_period",
                table: "products");

            migrationBuilder.DropColumn(
                name: "min_rent_period",
                table: "products");

            migrationBuilder.DropColumn(
                name: "rent_price",
                table: "products");

            migrationBuilder.DropColumn(
                name: "rent_unit",
                table: "products");

            migrationBuilder.DropColumn(
                name: "rentable_quantity",
                table: "products");

            migrationBuilder.Sql(@"
    ALTER TABLE payments ALTER COLUMN payment_method DROP DEFAULT;

    ALTER TABLE payments
    ALTER COLUMN payment_method TYPE integer
    USING CASE payment_method
        WHEN 'Cash' THEN 1
        WHEN 'CardTransfer' THEN 2
        ELSE 1
    END;
");
        }
    }
}
