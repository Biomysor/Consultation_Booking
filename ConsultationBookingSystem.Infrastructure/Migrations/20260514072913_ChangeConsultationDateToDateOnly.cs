using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsultationBookingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeConsultationDateToDateOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "ConsultationDate",
                table: "Consultations",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "ConsultationDate",
                table: "Consultations",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");
        }
    }
}
