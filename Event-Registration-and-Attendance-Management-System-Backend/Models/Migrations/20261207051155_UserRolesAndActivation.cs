using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEvent.Models.Migrations
{
    /// <inheritdoc />
    public partial class UserRolesAndActivation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false),
                    role = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role });
                    table.CheckConstraint("ck_user_roles_role", "role IN ('Admin','Organiser','Staff','Speaker','Participant')");
                    table.ForeignKey(
                        name: "fk_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role",
                table: "user_roles",
                column: "role");

            // A1: chép role cũ sang user_roles trước khi xóa cột; tài khoản cá nhân (Staff/Speaker) luôn có thêm Participant
            migrationBuilder.Sql("""
                INSERT INTO user_roles (user_id, role) SELECT id, role FROM users;
                INSERT INTO user_roles (user_id, role) SELECT id, 'Participant' FROM users WHERE role IN ('Staff', 'Speaker');
                """);

            migrationBuilder.DropForeignKey(
                name: "fk_users_users_managed_by_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_users_managed_by_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_users_role",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "ck_users_role",
                table: "users");

            migrationBuilder.DropColumn(
                name: "managed_by_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "role",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "activation_code_hash",
                table: "users",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "activation_code_hash",
                table: "users");

            // Tài khoản chưa kích hoạt: đặt hash BCrypt của một chuỗi ngẫu nhiên đã bỏ đi (không ai đăng nhập được),
            // tránh chuỗi rỗng làm BCrypt.Verify ném lỗi khi đăng nhập
            migrationBuilder.Sql("UPDATE users SET password_hash = '$2a$11$LQ2hWTxfNcl63H/lDgLCyemtLvKbL5Wa5iFW.DKuUZTJmeX3gdTgG' WHERE password_hash IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "managed_by_id",
                table: "users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "Participant");

            // Giữ 1 role ưu tiên cao nhất cho mỗi tài khoản
            migrationBuilder.Sql("""
                UPDATE u SET role = r.role
                FROM users u
                CROSS APPLY (
                    SELECT TOP 1 ur.role FROM user_roles ur WHERE ur.user_id = u.id
                    ORDER BY CASE ur.role WHEN 'Admin' THEN 0 WHEN 'Organiser' THEN 1 WHEN 'Staff' THEN 2 WHEN 'Speaker' THEN 3 ELSE 4 END
                ) r;
                """);

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.CreateIndex(
                name: "ix_users_managed_by_id",
                table: "users",
                column: "managed_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_role",
                table: "users",
                column: "role");

            migrationBuilder.AddCheckConstraint(
                name: "ck_users_role",
                table: "users",
                sql: "role IN ('Admin','Organiser','Staff','Speaker','Participant')");

            migrationBuilder.AddForeignKey(
                name: "fk_users_users_managed_by_id",
                table: "users",
                column: "managed_by_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
