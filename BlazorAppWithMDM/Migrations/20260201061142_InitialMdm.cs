using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorAppWithMDM.Migrations
{
    /// <inheritdoc />
    public partial class InitialMdm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterDevices",
                columns: table => new
                {
                    MasterDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwningDepartment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LifecycleStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDevices", x => x.MasterDeviceId);
                });

            migrationBuilder.CreateTable(
                name: "SourceDevices",
                columns: table => new
                {
                    SourceDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceSystem = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SourceRecordId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IngestedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SourceDevices", x => x.SourceDeviceId);
                });

            migrationBuilder.CreateTable(
                name: "DeviceLinks",
                columns: table => new
                {
                    DeviceLinkId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MasterDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchConfidence = table.Column<int>(type: "int", nullable: false),
                    MatchRule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    LinkedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceLinks", x => x.DeviceLinkId);
                    table.ForeignKey(
                        name: "FK_DeviceLinks_MasterDevices_MasterDeviceId",
                        column: x => x.MasterDeviceId,
                        principalTable: "MasterDevices",
                        principalColumn: "MasterDeviceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceLinks_SourceDevices_SourceDeviceId",
                        column: x => x.SourceDeviceId,
                        principalTable: "SourceDevices",
                        principalColumn: "SourceDeviceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceLinks_MasterDeviceId_SourceDeviceId",
                table: "DeviceLinks",
                columns: new[] { "MasterDeviceId", "SourceDeviceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeviceLinks_SourceDeviceId",
                table: "DeviceLinks",
                column: "SourceDeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDevices_Manufacturer_SerialNumber",
                table: "MasterDevices",
                columns: new[] { "Manufacturer", "SerialNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SourceDevices_SourceSystem_SourceRecordId",
                table: "SourceDevices",
                columns: new[] { "SourceSystem", "SourceRecordId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceLinks");

            migrationBuilder.DropTable(
                name: "MasterDevices");

            migrationBuilder.DropTable(
                name: "SourceDevices");
        }
    }
}
