using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixMemberWorkoutPlanRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_workoutplans_Members_MemberId",
                table: "workoutplans");

            migrationBuilder.AddForeignKey(
                name: "FK_workoutplans_Members_MemberId",
                table: "workoutplans",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_workoutplans_Members_MemberId",
                table: "workoutplans");

            migrationBuilder.AddForeignKey(
                name: "FK_workoutplans_Members_MemberId",
                table: "workoutplans",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId");
        }
    }
}
