using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdmissionWorkflowManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "decision_at",
                table: "admission_applications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "decision_by_user_id",
                table: "admission_applications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "decision_reason",
                table: "admission_applications",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "decision_remarks",
                table: "admission_applications",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "review_started_at",
                table: "admission_applications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "reviewer_user_id",
                table: "admission_applications",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_admission_applications_decision_at",
                table: "admission_applications",
                column: "decision_at");

            migrationBuilder.CreateIndex(
                name: "ix_admission_applications_decision_by",
                table: "admission_applications",
                column: "decision_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_admission_applications_school_reviewer_status",
                table: "admission_applications",
                columns: new[] { "school_id", "reviewer_user_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_admission_applications_decision_at",
                table: "admission_applications");

            migrationBuilder.DropIndex(
                name: "ix_admission_applications_decision_by",
                table: "admission_applications");

            migrationBuilder.DropIndex(
                name: "ix_admission_applications_school_reviewer_status",
                table: "admission_applications");

            migrationBuilder.DropColumn(
                name: "decision_at",
                table: "admission_applications");

            migrationBuilder.DropColumn(
                name: "decision_by_user_id",
                table: "admission_applications");

            migrationBuilder.DropColumn(
                name: "decision_reason",
                table: "admission_applications");

            migrationBuilder.DropColumn(
                name: "decision_remarks",
                table: "admission_applications");

            migrationBuilder.DropColumn(
                name: "review_started_at",
                table: "admission_applications");

            migrationBuilder.DropColumn(
                name: "reviewer_user_id",
                table: "admission_applications");
        }
    }
}
