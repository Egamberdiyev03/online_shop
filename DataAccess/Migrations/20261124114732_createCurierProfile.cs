using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class createCurierProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "product_image",
                table: "products",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "curier_profile_id",
                table: "payments",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "assigned_at",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "curier_profile_id",
                table: "orders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "delivered_at",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_address",
                table: "orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "delivery_latitude",
                table: "orders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "delivery_longitude",
                table: "orders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_notes",
                table: "orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "picked_up_at",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "categories",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "curier_profiles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    vehicle_type = table.Column<int>(type: "integer", nullable: false),
                    license = table.Column<string>(type: "text", nullable: true),
                    profile_picture_url = table.Column<string>(type: "text", nullable: true),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_online = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_curier_profiles", x => x.id);
                    table.ForeignKey(
                        name: "fk_curier_profiles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "curier_cash_handover",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    curier_profile_id = table.Column<int>(type: "integer", nullable: false),
                    company_branch_id = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    handed_over_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    received_by_user_id = table.Column<int>(type: "integer", nullable: true),
                    note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_curier_cash_handover", x => x.id);
                    table.ForeignKey(
                        name: "fk_curier_cash_handover_curier_profiles_curier_profile_id",
                        column: x => x.curier_profile_id,
                        principalTable: "curier_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_payments_curier_profile_id",
                table: "payments",
                column: "curier_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_orders_curier_profile_id",
                table: "orders",
                column: "curier_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_curier_cash_handover_curier_profile_id",
                table: "curier_cash_handover",
                column: "curier_profile_id");

            migrationBuilder.CreateIndex(
                name: "ix_curier_profiles_user_id",
                table: "curier_profiles",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_orders_curier_profiles_curier_profile_id",
                table: "orders",
                column: "curier_profile_id",
                principalTable: "curier_profiles",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_payments_curier_profiles_curier_profile_id",
                table: "payments",
                column: "curier_profile_id",
                principalTable: "curier_profiles",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_orders_curier_profiles_curier_profile_id",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "fk_payments_curier_profiles_curier_profile_id",
                table: "payments");

            migrationBuilder.DropTable(
                name: "curier_cash_handover");

            migrationBuilder.DropTable(
                name: "curier_profiles");

            migrationBuilder.DropIndex(
                name: "ix_payments_curier_profile_id",
                table: "payments");

            migrationBuilder.DropIndex(
                name: "ix_orders_curier_profile_id",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "curier_profile_id",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "assigned_at",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "curier_profile_id",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "delivered_at",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "delivery_address",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "delivery_latitude",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "delivery_longitude",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "delivery_notes",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "picked_up_at",
                table: "orders");

            migrationBuilder.AlterColumn<string>(
                name: "product_image",
                table: "products",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "categories",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
