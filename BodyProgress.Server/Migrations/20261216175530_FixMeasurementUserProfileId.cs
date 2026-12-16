using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BodyProgress.Server.Migrations
{
    /// <inheritdoc />
    public partial class FixMeasurementUserProfileId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Measurements_UserProfiles_UserProfileId",
                table: "Measurements");

            migrationBuilder.DropColumn(
                name: "UserProfiletId",
                table: "Measurements");

            migrationBuilder.AlterColumn<int>(
                name: "UserProfileId",
                table: "Measurements",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Measurements_UserProfiles_UserProfileId",
                table: "Measurements",
                column: "UserProfileId",
                principalTable: "UserProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Measurements_UserProfiles_UserProfileId",
                table: "Measurements");

            migrationBuilder.AlterColumn<int>(
                name: "UserProfileId",
                table: "Measurements",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "UserProfiletId",
                table: "Measurements",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Measurements_UserProfiles_UserProfileId",
                table: "Measurements",
                column: "UserProfileId",
                principalTable: "UserProfiles",
                principalColumn: "Id");
        }
    }
}
