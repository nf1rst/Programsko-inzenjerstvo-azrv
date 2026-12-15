using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prog_ing_azrv.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddMeetingReviewRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MeetingReviews_MeetingId",
                table: "MeetingReviews");

            migrationBuilder.AddColumn<int>(
                name: "MeetingStatus",
                table: "Meetings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "MeetingReviews",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ReviewedUserID",
                table: "MeetingReviews",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewerID",
                table: "MeetingReviews",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingReviews_MeetingId_ReviewerID",
                table: "MeetingReviews",
                columns: new[] { "MeetingId", "ReviewerID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeetingReviews_ReviewedUserID",
                table: "MeetingReviews",
                column: "ReviewedUserID");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingReviews_ReviewerID",
                table: "MeetingReviews",
                column: "ReviewerID");

            migrationBuilder.AddForeignKey(
                name: "FK_MeetingReviews_AspNetUsers_ReviewedUserID",
                table: "MeetingReviews",
                column: "ReviewedUserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MeetingReviews_AspNetUsers_ReviewerID",
                table: "MeetingReviews",
                column: "ReviewerID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MeetingReviews_AspNetUsers_ReviewedUserID",
                table: "MeetingReviews");

            migrationBuilder.DropForeignKey(
                name: "FK_MeetingReviews_AspNetUsers_ReviewerID",
                table: "MeetingReviews");

            migrationBuilder.DropIndex(
                name: "IX_MeetingReviews_MeetingId_ReviewerID",
                table: "MeetingReviews");

            migrationBuilder.DropIndex(
                name: "IX_MeetingReviews_ReviewedUserID",
                table: "MeetingReviews");

            migrationBuilder.DropIndex(
                name: "IX_MeetingReviews_ReviewerID",
                table: "MeetingReviews");

            migrationBuilder.DropColumn(
                name: "MeetingStatus",
                table: "Meetings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "MeetingReviews");

            migrationBuilder.DropColumn(
                name: "ReviewedUserID",
                table: "MeetingReviews");

            migrationBuilder.DropColumn(
                name: "ReviewerID",
                table: "MeetingReviews");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingReviews_MeetingId",
                table: "MeetingReviews",
                column: "MeetingId");
        }
    }
}
