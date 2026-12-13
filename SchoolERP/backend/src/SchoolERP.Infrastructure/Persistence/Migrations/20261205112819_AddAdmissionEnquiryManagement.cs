using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdmissionEnquiryManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admission_enquiries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    school_id = table.Column<Guid>(type: "uuid", nullable: false),
                    campus_id = table.Column<Guid>(type: "uuid", nullable: true),
                    enquiry_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    academic_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    interested_class_id = table.Column<Guid>(type: "uuid", nullable: true),
                    student_first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    student_middle_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    student_last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    student_date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
                    student_gender = table.Column<int>(type: "integer", nullable: true),
                    parent_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    primary_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    alternate_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    source = table.Column<int>(type: "integer", nullable: false),
                    source_details = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    assigned_to_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    enquiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    next_follow_up_date = table.Column<DateOnly>(type: "date", nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    contacted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    qualified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    application_started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closure_reason = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admission_enquiries", x => x.id);
                    table.UniqueConstraint("AK_admission_enquiries_tenant_id_school_id_id", x => new { x.tenant_id, x.school_id, x.id });
                    table.ForeignKey(
                        name: "FK_admission_enquiries_academic_years_tenant_id_school_id_acad~",
                        columns: x => new { x.tenant_id, x.school_id, x.academic_year_id },
                        principalTable: "academic_years",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_enquiries_campuses_tenant_id_school_id_campus_id",
                        columns: x => new { x.tenant_id, x.school_id, x.campus_id },
                        principalTable: "campuses",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_enquiries_school_classes_tenant_id_school_id_acad~",
                        columns: x => new { x.tenant_id, x.school_id, x.academic_year_id, x.interested_class_id },
                        principalTable: "school_classes",
                        principalColumns: new[] { "tenant_id", "school_id", "academic_year_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_enquiries_schools_tenant_id_school_id",
                        columns: x => new { x.tenant_id, x.school_id },
                        principalTable: "schools",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_admission_enquiries_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "admission_enquiry_follow_ups",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    school_id = table.Column<Guid>(type: "uuid", nullable: false),
                    admission_enquiry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    occurred_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    next_follow_up_date = table.Column<DateOnly>(type: "date", nullable: true),
                    summary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admission_enquiry_follow_ups", x => x.id);
                    table.ForeignKey(
                        name: "FK_admission_enquiry_follow_ups_admission_enquiries_tenant_id_~",
                        columns: x => new { x.tenant_id, x.school_id, x.admission_enquiry_id },
                        principalTable: "admission_enquiries",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_academic_year_id",
                table: "admission_enquiries",
                column: "academic_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_campus_id",
                table: "admission_enquiries",
                column: "campus_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_interested_class_id",
                table: "admission_enquiries",
                column: "interested_class_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_school_id",
                table: "admission_enquiries",
                column: "school_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_school_id_assigned_to_user_id_status",
                table: "admission_enquiries",
                columns: new[] { "school_id", "assigned_to_user_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_school_id_next_follow_up_date",
                table: "admission_enquiries",
                columns: new[] { "school_id", "next_follow_up_date" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_school_id_status",
                table: "admission_enquiries",
                columns: new[] { "school_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_tenant_id",
                table: "admission_enquiries",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_tenant_id_school_id_academic_year_id_in~",
                table: "admission_enquiries",
                columns: new[] { "tenant_id", "school_id", "academic_year_id", "interested_class_id" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiries_tenant_id_school_id_campus_id",
                table: "admission_enquiries",
                columns: new[] { "tenant_id", "school_id", "campus_id" });

            migrationBuilder.CreateIndex(
                name: "ux_admission_enquiries_school_number",
                table: "admission_enquiries",
                columns: new[] { "school_id", "enquiry_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiry_follow_ups_admission_enquiry_id",
                table: "admission_enquiry_follow_ups",
                column: "admission_enquiry_id");

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiry_follow_ups_school_id_occurred_at_utc",
                table: "admission_enquiry_follow_ups",
                columns: new[] { "school_id", "occurred_at_utc" });

            migrationBuilder.CreateIndex(
                name: "IX_admission_enquiry_follow_ups_tenant_id_school_id_admission_~",
                table: "admission_enquiry_follow_ups",
                columns: new[] { "tenant_id", "school_id", "admission_enquiry_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admission_enquiry_follow_ups");

            migrationBuilder.DropTable(
                name: "admission_enquiries");
        }
    }
}
