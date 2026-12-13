using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdmissionApplicationManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admission_applications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    school_id = table.Column<Guid>(type: "uuid", nullable: false),
                    admission_enquiry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    campus_id = table.Column<Guid>(type: "uuid", nullable: true),
                    academic_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    applied_class_id = table.Column<Guid>(type: "uuid", nullable: false),
                    application_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    student_first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    student_middle_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    student_last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    preferred_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    date_of_birth = table.Column<DateOnly>(type: "date", nullable: false),
                    gender = table.Column<int>(type: "integer", nullable: false),
                    blood_group = table.Column<int>(type: "integer", nullable: true),
                    parent_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    primary_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    alternate_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    nationality = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    mother_tongue = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    religion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    aadhaar_last4 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    application_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    source = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    submitted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    withdrawn_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    withdrawal_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cancellation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admission_applications", x => x.id);
                    table.ForeignKey(
                        name: "FK_admission_applications_academic_years_tenant_id_school_id_a~",
                        columns: x => new { x.tenant_id, x.school_id, x.academic_year_id },
                        principalTable: "academic_years",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_applications_admission_enquiries_tenant_id_school~",
                        columns: x => new { x.tenant_id, x.school_id, x.admission_enquiry_id },
                        principalTable: "admission_enquiries",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_applications_campuses_tenant_id_school_id_campus_~",
                        columns: x => new { x.tenant_id, x.school_id, x.campus_id },
                        principalTable: "campuses",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_applications_school_classes_tenant_id_school_id_a~",
                        columns: x => new { x.tenant_id, x.school_id, x.academic_year_id, x.applied_class_id },
                        principalTable: "school_classes",
                        principalColumns: new[] { "tenant_id", "school_id", "academic_year_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_campus_id",
                table: "admission_applications",
                column: "campus_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_school_id",
                table: "admission_applications",
                column: "school_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_school_id_academic_year_id_status",
                table: "admission_applications",
                columns: new[] { "school_id", "academic_year_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_school_id_application_date",
                table: "admission_applications",
                columns: new[] { "school_id", "application_date" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_school_id_status",
                table: "admission_applications",
                columns: new[] { "school_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_tenant_id",
                table: "admission_applications",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_tenant_id_school_id_academic_year_id~",
                table: "admission_applications",
                columns: new[] { "tenant_id", "school_id", "academic_year_id", "applied_class_id" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_tenant_id_school_id_admission_enquir~",
                table: "admission_applications",
                columns: new[] { "tenant_id", "school_id", "admission_enquiry_id" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_applications_tenant_id_school_id_campus_id",
                table: "admission_applications",
                columns: new[] { "tenant_id", "school_id", "campus_id" });

            migrationBuilder.CreateIndex(
                name: "ux_admission_applications_enquiry",
                table: "admission_applications",
                column: "admission_enquiry_id",
                unique: true,
                filter: "admission_enquiry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_admission_applications_school_number",
                table: "admission_applications",
                columns: new[] { "school_id", "application_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admission_applications");
        }
    }
}
