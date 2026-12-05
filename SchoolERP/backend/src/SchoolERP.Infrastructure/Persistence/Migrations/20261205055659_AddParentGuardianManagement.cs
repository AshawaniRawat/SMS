using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddParentGuardianManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_students_tenant_id_school_id_id",
                table: "students",
                columns: new[] { "tenant_id", "school_id", "id" });

            migrationBuilder.CreateTable(
                name: "parent_guardians",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    school_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    middle_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    preferred_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    primary_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    alternate_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    occupation = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    employer_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    education = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    annual_income_range = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    nationality = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    address_line1 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    address_line2 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    state = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    postal_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parent_guardians", x => x.id);
                    table.UniqueConstraint("AK_parent_guardians_tenant_id_school_id_id", x => new { x.tenant_id, x.school_id, x.id });
                    table.CheckConstraint("ck_parent_guardians_status", "status BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_parent_guardians_schools_tenant_id_school_id",
                        columns: x => new { x.tenant_id, x.school_id },
                        principalTable: "schools",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_parent_guardians_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_guardians",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    school_id = table.Column<Guid>(type: "uuid", nullable: false),
                    student_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_guardian_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_type = table.Column<int>(type: "integer", nullable: false),
                    is_primary_guardian = table.Column<bool>(type: "boolean", nullable: false),
                    is_emergency_contact = table.Column<bool>(type: "boolean", nullable: false),
                    lives_with_student = table.Column<bool>(type: "boolean", nullable: false),
                    has_pickup_authorization = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_guardians", x => x.id);
                    table.CheckConstraint("ck_student_guardians_display_order", "display_order >= 0");
                    table.CheckConstraint("ck_student_guardians_relationship", "relationship_type IN (1,2,3,4,5,6,7,8,9,10,11,12,99)");
                    table.ForeignKey(
                        name: "FK_student_guardians_parent_guardians_tenant_id_school_id_pare~",
                        columns: x => new { x.tenant_id, x.school_id, x.parent_guardian_id },
                        principalTable: "parent_guardians",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_guardians_students_tenant_id_school_id_student_id",
                        columns: x => new { x.tenant_id, x.school_id, x.student_id },
                        principalTable: "students",
                        principalColumns: new[] { "tenant_id", "school_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_parent_guardians_school_id",
                table: "parent_guardians",
                column: "school_id");

            migrationBuilder.CreateIndex(
                name: "IX_parent_guardians_school_id_email",
                table: "parent_guardians",
                columns: new[] { "school_id", "email" });

            migrationBuilder.CreateIndex(
                name: "IX_parent_guardians_school_id_last_name",
                table: "parent_guardians",
                columns: new[] { "school_id", "last_name" });

            migrationBuilder.CreateIndex(
                name: "IX_parent_guardians_school_id_primary_phone",
                table: "parent_guardians",
                columns: new[] { "school_id", "primary_phone" });

            migrationBuilder.CreateIndex(
                name: "IX_parent_guardians_status",
                table: "parent_guardians",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_parent_guardians_tenant_id",
                table: "parent_guardians",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_guardians_parent_guardian_id",
                table: "student_guardians",
                column: "parent_guardian_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_guardians_relationship_type",
                table: "student_guardians",
                column: "relationship_type");

            migrationBuilder.CreateIndex(
                name: "IX_student_guardians_school_id",
                table: "student_guardians",
                column: "school_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_guardians_tenant_id_school_id_parent_guardian_id",
                table: "student_guardians",
                columns: new[] { "tenant_id", "school_id", "parent_guardian_id" });

            migrationBuilder.CreateIndex(
                name: "IX_student_guardians_tenant_id_school_id_student_id",
                table: "student_guardians",
                columns: new[] { "tenant_id", "school_id", "student_id" });

            migrationBuilder.CreateIndex(
                name: "ux_student_guardians_primary",
                table: "student_guardians",
                column: "student_id",
                unique: true,
                filter: "is_primary_guardian = true");

            migrationBuilder.CreateIndex(
                name: "ux_student_guardians_student_parent",
                table: "student_guardians",
                columns: new[] { "student_id", "parent_guardian_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "student_guardians");

            migrationBuilder.DropTable(
                name: "parent_guardians");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_students_tenant_id_school_id_id",
                table: "students");
        }
    }
}
