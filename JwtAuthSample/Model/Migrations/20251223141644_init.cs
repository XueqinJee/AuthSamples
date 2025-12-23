using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JwtAuthSample.Model.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    birthday = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    last_login_time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    last_login_ip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    create_time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "access_token",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false, comment: "外键，用户"),
                    token_id = table.Column<string>(type: "varchar(200)", nullable: true, comment: "Token ID"),
                    refresh_token = table.Column<string>(type: "varchar(200)", nullable: true, comment: "刷新Token"),
                    issued_at = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "颁发时间"),
                    expires_at = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "过期时间"),
                    status = table.Column<int>(type: "int", nullable: false, comment: "状态：0：None，1：有效、2：无效、3：过期"),
                    device = table.Column<string>(type: "varchar(60)", nullable: true, comment: "设备"),
                    client_ip = table.Column<string>(type: "varchar(32)", nullable: true, comment: "设备IP"),
                    user_agent = table.Column<string>(type: "varchar(200)", nullable: true, comment: "客户端 浏览器/设备信息"),
                    last_refresh_at = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后一次Token刷新时间"),
                    create_time = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_token", x => x.id);
                    table.ForeignKey(
                        name: "FK_access_token_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Token存放");

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "avatar", "birthday", "create_time", "email", "last_login_ip", "last_login_time", "password", "phone", "user_name" },
                values: new object[,]
                {
                    { 1, null, null, new DateTime(2025, 12, 23, 22, 16, 44, 412, DateTimeKind.Local).AddTicks(8257), "xueqin.cao@bwcs.mal", null, null, "123456", null, "Admin" },
                    { 2, null, null, new DateTime(2025, 12, 23, 22, 16, 44, 412, DateTimeKind.Local).AddTicks(8260), "root.cao@bwcs.mal", null, null, "123456", null, "Root" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_access_token_user_id",
                table: "access_token",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "access_token");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
