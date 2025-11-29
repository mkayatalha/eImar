using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace eImar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Apis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ApiName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Apis", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DeveloperLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeveloperLogs", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Filepath = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EbysLink = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifGroups", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifGroupTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifGroupTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Tc = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Processes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessStepTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Type = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessStepTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Signatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DocumentRef = table.Column<int>(type: "int", nullable: true),
                    DocumentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Signatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Signatures_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifGroupMuellifGroupType",
                columns: table => new
                {
                    MuellifGroupTypesId = table.Column<int>(type: "int", nullable: false),
                    MuellifGroupsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifGroupMuellifGroupType", x => new { x.MuellifGroupTypesId, x.MuellifGroupsId });
                    table.ForeignKey(
                        name: "FK_MuellifGroupMuellifGroupType_MuellifGroupTypes_MuellifGroupT~",
                        column: x => x.MuellifGroupTypesId,
                        principalTable: "MuellifGroupTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MuellifGroupMuellifGroupType_MuellifGroups_MuellifGroupsId",
                        column: x => x.MuellifGroupsId,
                        principalTable: "MuellifGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Muellifs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Type = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PersonRef = table.Column<int>(type: "int", nullable: true),
                    PersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Muellifs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Muellifs_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WebUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PersonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebUsers_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DisplayTitle = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    ProcessStepTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessSteps_ProcessStepTypes_ProcessStepTypeId",
                        column: x => x.ProcessStepTypeId,
                        principalTable: "ProcessStepTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessSteps_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    MuellifGroupId = table.Column<int>(type: "int", nullable: true),
                    MuellifTypeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessRoles_MuellifGroups_MuellifGroupId",
                        column: x => x.MuellifGroupId,
                        principalTable: "MuellifGroups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessRoles_MuellifTypes_MuellifTypeId",
                        column: x => x.MuellifTypeId,
                        principalTable: "MuellifTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessRoles_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifMuellifGroup",
                columns: table => new
                {
                    MuellifGroupsId = table.Column<int>(type: "int", nullable: false),
                    MuellifsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifMuellifGroup", x => new { x.MuellifGroupsId, x.MuellifsId });
                    table.ForeignKey(
                        name: "FK_MuellifMuellifGroup_MuellifGroups_MuellifGroupsId",
                        column: x => x.MuellifGroupsId,
                        principalTable: "MuellifGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MuellifMuellifGroup_Muellifs_MuellifsId",
                        column: x => x.MuellifsId,
                        principalTable: "Muellifs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifMuellifType",
                columns: table => new
                {
                    MuellifTypesId = table.Column<int>(type: "int", nullable: false),
                    MuellifsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifMuellifType", x => new { x.MuellifTypesId, x.MuellifsId });
                    table.ForeignKey(
                        name: "FK_MuellifMuellifType_MuellifTypes_MuellifTypesId",
                        column: x => x.MuellifTypesId,
                        principalTable: "MuellifTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MuellifMuellifType_Muellifs_MuellifsId",
                        column: x => x.MuellifsId,
                        principalTable: "Muellifs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuellifWebUser",
                columns: table => new
                {
                    MuellifsId = table.Column<int>(type: "int", nullable: false),
                    WebUsersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuellifWebUser", x => new { x.MuellifsId, x.WebUsersId });
                    table.ForeignKey(
                        name: "FK_MuellifWebUser_Muellifs_MuellifsId",
                        column: x => x.MuellifsId,
                        principalTable: "Muellifs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MuellifWebUser_WebUsers_WebUsersId",
                        column: x => x.WebUsersId,
                        principalTable: "WebUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RoleWebUser",
                columns: table => new
                {
                    RolesId = table.Column<int>(type: "int", nullable: false),
                    WebUsersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleWebUser", x => new { x.RolesId, x.WebUsersId });
                    table.ForeignKey(
                        name: "FK_RoleWebUser_Roles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleWebUser_WebUsers_WebUsersId",
                        column: x => x.WebUsersId,
                        principalTable: "WebUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    State = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    CurrentProcessStepId = table.Column<int>(type: "int", nullable: false),
                    BasvuranWebUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessApplications_ProcessSteps_CurrentProcessStepId",
                        column: x => x.CurrentProcessStepId,
                        principalTable: "ProcessSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessApplications_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessApplications_WebUsers_BasvuranWebUserId",
                        column: x => x.BasvuranWebUserId,
                        principalTable: "WebUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NotificationProcessRole",
                columns: table => new
                {
                    NotificationsId = table.Column<int>(type: "int", nullable: false),
                    ProcessRolesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationProcessRole", x => new { x.NotificationsId, x.ProcessRolesId });
                    table.ForeignKey(
                        name: "FK_NotificationProcessRole_Notifications_NotificationsId",
                        column: x => x.NotificationsId,
                        principalTable: "Notifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotificationProcessRole_ProcessRoles_ProcessRolesId",
                        column: x => x.ProcessRolesId,
                        principalTable: "ProcessRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PersonProcessRole",
                columns: table => new
                {
                    PeopleId = table.Column<int>(type: "int", nullable: false),
                    ProcessRolesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonProcessRole", x => new { x.PeopleId, x.ProcessRolesId });
                    table.ForeignKey(
                        name: "FK_PersonProcessRole_Persons_PeopleId",
                        column: x => x.PeopleId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonProcessRole_ProcessRoles_ProcessRolesId",
                        column: x => x.ProcessRolesId,
                        principalTable: "ProcessRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Shared = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    DisplayName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    KeywordName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Classtype = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AllowedDocumentExtensions = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MultipleFileAllowed = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    EbysKayitYapilacakMi = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    Options = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TahakkukKalemiId = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProcessRoleRef = table.Column<int>(type: "int", nullable: true),
                    ProcessRoleId = table.Column<int>(type: "int", nullable: true),
                    WebUserRef = table.Column<int>(type: "int", nullable: true),
                    WebUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessEntries_ProcessRoles_ProcessRoleId",
                        column: x => x.ProcessRoleId,
                        principalTable: "ProcessRoles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessEntries_WebUsers_WebUserId",
                        column: x => x.WebUserId,
                        principalTable: "WebUsers",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessStepAuthorizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Yetki = table.Column<int>(type: "int", nullable: true),
                    ProcessRoleRef = table.Column<int>(type: "int", nullable: false),
                    ProcessRoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessStepAuthorizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessStepAuthorizations_ProcessRoles_ProcessRoleId",
                        column: x => x.ProcessRoleId,
                        principalTable: "ProcessRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ApiRequestParameters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ParameterName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    StaticValue = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ApiRef = table.Column<int>(type: "int", nullable: false),
                    ApiId = table.Column<int>(type: "int", nullable: false),
                    ProcessEntryRef = table.Column<int>(type: "int", nullable: true),
                    ProcessEntryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiRequestParameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApiRequestParameters_Apis_ApiId",
                        column: x => x.ApiId,
                        principalTable: "Apis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApiRequestParameters_ProcessEntries_ProcessEntryId",
                        column: x => x.ProcessEntryId,
                        principalTable: "ProcessEntries",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ApiResponseParameters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ParameterName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ApiRef = table.Column<int>(type: "int", nullable: false),
                    ApiId = table.Column<int>(type: "int", nullable: false),
                    ProcessEntryRef = table.Column<int>(type: "int", nullable: true),
                    ProcessEntryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiResponseParameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApiResponseParameters_Apis_ApiId",
                        column: x => x.ApiId,
                        principalTable: "Apis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApiResponseParameters_ProcessEntries_ProcessEntryId",
                        column: x => x.ProcessEntryId,
                        principalTable: "ProcessEntries",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PePsConnections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ViewType = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ProcessStepRef = table.Column<int>(type: "int", nullable: false),
                    ProcessStepId = table.Column<int>(type: "int", nullable: false),
                    ProcessEntryRef = table.Column<int>(type: "int", nullable: false),
                    ProcessEntryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PePsConnections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PePsConnections_ProcessEntries_ProcessEntryId",
                        column: x => x.ProcessEntryId,
                        principalTable: "ProcessEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PePsConnections_ProcessSteps_ProcessStepId",
                        column: x => x.ProcessStepId,
                        principalTable: "ProcessSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessEntryAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TextAnswer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DatetimeAnswer = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    BoolAnswer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TcAnswer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneAnswer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailAnswer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    NumberAnswer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TahakkukId = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TahakkukYapilmisMi = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ProcessApplicationId = table.Column<int>(type: "int", nullable: false),
                    ProcessEntryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessEntryAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessEntryAnswers_ProcessApplications_ProcessApplicationId",
                        column: x => x.ProcessApplicationId,
                        principalTable: "ProcessApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessEntryAnswers_ProcessEntries_ProcessEntryId",
                        column: x => x.ProcessEntryId,
                        principalTable: "ProcessEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessProcessEntry",
                columns: table => new
                {
                    ProcessEntriesId = table.Column<int>(type: "int", nullable: false),
                    ProcessesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessProcessEntry", x => new { x.ProcessEntriesId, x.ProcessesId });
                    table.ForeignKey(
                        name: "FK_ProcessProcessEntry_ProcessEntries_ProcessEntriesId",
                        column: x => x.ProcessEntriesId,
                        principalTable: "ProcessEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessProcessEntry_Processes_ProcessesId",
                        column: x => x.ProcessesId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessStepProcessStepAuthorization",
                columns: table => new
                {
                    ProcessStepAuthorizationsId = table.Column<int>(type: "int", nullable: false),
                    ProcessStepsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessStepProcessStepAuthorization", x => new { x.ProcessStepAuthorizationsId, x.ProcessStepsId });
                    table.ForeignKey(
                        name: "FK_ProcessStepProcessStepAuthorization_ProcessStepAuthorization~",
                        column: x => x.ProcessStepAuthorizationsId,
                        principalTable: "ProcessStepAuthorizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessStepProcessStepAuthorization_ProcessSteps_ProcessStep~",
                        column: x => x.ProcessStepsId,
                        principalTable: "ProcessSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DocumentInProcessEntryAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ProcessEntryAnswerId = table.Column<int>(type: "int", nullable: false),
                    DocumentRef = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentInProcessEntryAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentInProcessEntryAnswers_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentInProcessEntryAnswers_ProcessEntryAnswers_ProcessEnt~",
                        column: x => x.ProcessEntryAnswerId,
                        principalTable: "ProcessEntryAnswers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NotificationProcessAction",
                columns: table => new
                {
                    NotificationsId = table.Column<int>(type: "int", nullable: false),
                    ProcessActionsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationProcessAction", x => new { x.NotificationsId, x.ProcessActionsId });
                    table.ForeignKey(
                        name: "FK_NotificationProcessAction_Notifications_NotificationsId",
                        column: x => x.NotificationsId,
                        principalTable: "Notifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessActionConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderOfCondition = table.Column<int>(type: "int", nullable: false),
                    ConditionedProcessEntryAnswerValue = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProcessActionId = table.Column<int>(type: "int", nullable: false),
                    ConditionedProcessEntryId = table.Column<int>(type: "int", nullable: true),
                    ConditionedApiId = table.Column<int>(type: "int", nullable: true),
                    ToProcessStepId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessActionConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessActionConditions_Apis_ConditionedApiId",
                        column: x => x.ConditionedApiId,
                        principalTable: "Apis",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessActionConditions_ProcessEntries_ConditionedProcessEnt~",
                        column: x => x.ConditionedProcessEntryId,
                        principalTable: "ProcessEntries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessActionConditions_ProcessSteps_ToProcessStepId",
                        column: x => x.ToProcessStepId,
                        principalTable: "ProcessSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessActions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProcessStepId = table.Column<int>(type: "int", nullable: false),
                    DefaultProcessActionConditionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessActions_ProcessActionConditions_DefaultProcessActionC~",
                        column: x => x.DefaultProcessActionConditionId,
                        principalTable: "ProcessActionConditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcessActions_ProcessSteps_ProcessStepId",
                        column: x => x.ProcessStepId,
                        principalTable: "ProcessSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProcessActionHistoryEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EntryOrder = table.Column<int>(type: "int", nullable: false),
                    LogString = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProcessActionId = table.Column<int>(type: "int", nullable: false),
                    ProcessApplicationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessActionHistoryEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessActionHistoryEntries_ProcessActions_ProcessActionId",
                        column: x => x.ProcessActionId,
                        principalTable: "ProcessActions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessActionHistoryEntries_ProcessApplications_ProcessAppli~",
                        column: x => x.ProcessApplicationId,
                        principalTable: "ProcessApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "Id", "Tc" },
                values: new object[] { 1, "11111111111" });

            migrationBuilder.InsertData(
                table: "ProcessStepTypes",
                columns: new[] { "Id", "Type" },
                values: new object[] { 1, "Standart Adım" });

            migrationBuilder.InsertData(
                table: "Processes",
                columns: new[] { "Id", "Title" },
                values: new object[] { 1, "Bilgi Amaçlı İmar Durumu" });

            migrationBuilder.InsertData(
                table: "ProcessRoles",
                columns: new[] { "Id", "MuellifGroupId", "MuellifTypeId", "Name", "ProcessId", "RoleId" },
                values: new object[,]
                {
                    { 1, null, null, "Vatandaş", 1, null },
                    { 2, null, null, "Belediye Yetkilisi", 1, null },
                    { 3, null, null, "Raportör", 1, null },
                    { 4, null, null, "Kontrol", 1, null },
                    { 5, null, null, "Müdür", 1, null }
                });

            migrationBuilder.InsertData(
                table: "ProcessSteps",
                columns: new[] { "Id", "DisplayTitle", "ProcessId", "ProcessStepTypeId", "Title" },
                values: new object[,]
                {
                    { 1, "Başvuru yapıldı, onay bekleniyor.", 1, 1, "Başvuru Alındı" },
                    { 2, "Belge kontrolü yapılıyor.", 1, 1, "Belge Kontrol ve Tahakkuk" },
                    { 3, "Ödeme bekleniyor.", 1, 1, "Ödeme Bekleniyor" },
                    { 4, "Personel ataması bekleniyor.", 1, 1, "Atama Bekleniyor" },
                    { 5, "Belgeler hazırlanıyor.", 1, 1, "Belge Hazırlanıyor" },
                    { 6, "Raportör onayı bekleniyor.", 1, 1, "Raportör İmza Bekleniyor" },
                    { 7, "1. Kontrol onayı bekleniyor.", 1, 1, "1. Kontrol İmza Bekleniyor" },
                    { 8, "2. Kontrol onayı bekleniyor.", 1, 1, "2. Kontrol İmza Bekleniyor" },
                    { 9, "Müdür onayı bekleniyor.", 1, 1, "Müdür İmza Bekleniyor" },
                    { 10, "EBS çıkışı yapılıyor.", 1, 1, "EBS Çıkış" },
                    { 11, "Süreç tamamlandı.", 1, 1, "Tamamlandı" },
                    { 12, "İptal edildi.", 1, 1, "İptal Edildi" },
                    { 13, "Revizeye gönderildi.", 1, 1, "Revize" }
                });

            migrationBuilder.InsertData(
                table: "WebUsers",
                columns: new[] { "Id", "PersonId" },
                values: new object[] { 1, 1 });

            migrationBuilder.InsertData(
                table: "ProcessActions",
                columns: new[] { "Id", "DefaultProcessActionConditionId", "ProcessStepId", "Title" },
                values: new object[,]
                {
                    { 1, null, 1, "Onayla" },
                    { 2, null, 2, "Tahakkuk Gir" },
                    { 3, null, 3, "Ödeme Yap" },
                    { 4, null, 4, "Ata" },
                    { 5, null, 5, "Yükle" },
                    { 6, null, 6, "İmzala" },
                    { 7, null, 7, "İmzala" },
                    { 8, null, 8, "İmzala" },
                    { 9, null, 9, "İmzala" },
                    { 10, null, 10, "Tamamla" },
                    { 11, null, 1, "Revize" },
                    { 12, null, 13, "Tekrar" },
                    { 13, null, 3, "Süre Doldu" },
                    { 14, null, 1, "İptal" },
                    { 15, null, 2, "İptal" },
                    { 16, null, 7, "İade" },
                    { 17, null, 8, "İade" },
                    { 18, null, 9, "İade" }
                });

            migrationBuilder.InsertData(
                table: "ProcessActionConditions",
                columns: new[] { "Id", "ConditionedApiId", "ConditionedProcessEntryAnswerValue", "ConditionedProcessEntryId", "OrderOfCondition", "ProcessActionId", "ToProcessStepId" },
                values: new object[,]
                {
                    { 1, null, "", null, 1, 1, 2 },
                    { 2, null, "", null, 1, 2, 3 },
                    { 3, null, "", null, 1, 3, 4 },
                    { 4, null, "", null, 1, 4, 5 },
                    { 5, null, "", null, 1, 5, 6 },
                    { 6, null, "", null, 1, 6, 7 },
                    { 7, null, "", null, 1, 7, 8 },
                    { 8, null, "", null, 1, 8, 9 },
                    { 9, null, "", null, 1, 9, 10 },
                    { 10, null, "", null, 1, 10, 11 },
                    { 11, null, "", null, 1, 11, 13 },
                    { 12, null, "", null, 1, 12, 1 },
                    { 13, null, "", null, 1, 13, 12 },
                    { 14, null, "", null, 1, 14, 12 },
                    { 15, null, "", null, 1, 15, 12 },
                    { 16, null, "", null, 1, 16, 5 },
                    { 17, null, "", null, 1, 17, 5 },
                    { 18, null, "", null, 1, 18, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApiRequestParameters_ApiId",
                table: "ApiRequestParameters",
                column: "ApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiRequestParameters_ProcessEntryId",
                table: "ApiRequestParameters",
                column: "ProcessEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiResponseParameters_ApiId",
                table: "ApiResponseParameters",
                column: "ApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ApiResponseParameters_ProcessEntryId",
                table: "ApiResponseParameters",
                column: "ProcessEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInProcessEntryAnswers_DocumentId",
                table: "DocumentInProcessEntryAnswers",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInProcessEntryAnswers_ProcessEntryAnswerId",
                table: "DocumentInProcessEntryAnswers",
                column: "ProcessEntryAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_MuellifGroupMuellifGroupType_MuellifGroupsId",
                table: "MuellifGroupMuellifGroupType",
                column: "MuellifGroupsId");

            migrationBuilder.CreateIndex(
                name: "IX_MuellifMuellifGroup_MuellifsId",
                table: "MuellifMuellifGroup",
                column: "MuellifsId");

            migrationBuilder.CreateIndex(
                name: "IX_MuellifMuellifType_MuellifsId",
                table: "MuellifMuellifType",
                column: "MuellifsId");

            migrationBuilder.CreateIndex(
                name: "IX_Muellifs_PersonId",
                table: "Muellifs",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_MuellifWebUser_WebUsersId",
                table: "MuellifWebUser",
                column: "WebUsersId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationProcessAction_ProcessActionsId",
                table: "NotificationProcessAction",
                column: "ProcessActionsId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationProcessRole_ProcessRolesId",
                table: "NotificationProcessRole",
                column: "ProcessRolesId");

            migrationBuilder.CreateIndex(
                name: "IX_PePsConnections_ProcessEntryId",
                table: "PePsConnections",
                column: "ProcessEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_PePsConnections_ProcessStepId",
                table: "PePsConnections",
                column: "ProcessStepId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonProcessRole_ProcessRolesId",
                table: "PersonProcessRole",
                column: "ProcessRolesId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActionConditions_ConditionedApiId",
                table: "ProcessActionConditions",
                column: "ConditionedApiId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActionConditions_ConditionedProcessEntryId",
                table: "ProcessActionConditions",
                column: "ConditionedProcessEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActionConditions_ProcessActionId",
                table: "ProcessActionConditions",
                column: "ProcessActionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActionConditions_ToProcessStepId",
                table: "ProcessActionConditions",
                column: "ToProcessStepId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActionHistoryEntries_ProcessActionId",
                table: "ProcessActionHistoryEntries",
                column: "ProcessActionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActionHistoryEntries_ProcessApplicationId",
                table: "ProcessActionHistoryEntries",
                column: "ProcessApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActions_DefaultProcessActionConditionId",
                table: "ProcessActions",
                column: "DefaultProcessActionConditionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessActions_ProcessStepId",
                table: "ProcessActions",
                column: "ProcessStepId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessApplications_BasvuranWebUserId",
                table: "ProcessApplications",
                column: "BasvuranWebUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessApplications_CurrentProcessStepId",
                table: "ProcessApplications",
                column: "CurrentProcessStepId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessApplications_ProcessId",
                table: "ProcessApplications",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessEntries_ProcessRoleId",
                table: "ProcessEntries",
                column: "ProcessRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessEntries_WebUserId",
                table: "ProcessEntries",
                column: "WebUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessEntryAnswers_ProcessApplicationId",
                table: "ProcessEntryAnswers",
                column: "ProcessApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessEntryAnswers_ProcessEntryId",
                table: "ProcessEntryAnswers",
                column: "ProcessEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessProcessEntry_ProcessesId",
                table: "ProcessProcessEntry",
                column: "ProcessesId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRoles_MuellifGroupId",
                table: "ProcessRoles",
                column: "MuellifGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRoles_MuellifTypeId",
                table: "ProcessRoles",
                column: "MuellifTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRoles_ProcessId",
                table: "ProcessRoles",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRoles_RoleId",
                table: "ProcessRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessStepAuthorizations_ProcessRoleId",
                table: "ProcessStepAuthorizations",
                column: "ProcessRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessStepProcessStepAuthorization_ProcessStepsId",
                table: "ProcessStepProcessStepAuthorization",
                column: "ProcessStepsId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessSteps_ProcessId",
                table: "ProcessSteps",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessSteps_ProcessStepTypeId",
                table: "ProcessSteps",
                column: "ProcessStepTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleWebUser_WebUsersId",
                table: "RoleWebUser",
                column: "WebUsersId");

            migrationBuilder.CreateIndex(
                name: "IX_Signatures_DocumentId",
                table: "Signatures",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_WebUsers_PersonId",
                table: "WebUsers",
                column: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationProcessAction_ProcessActions_ProcessActionsId",
                table: "NotificationProcessAction",
                column: "ProcessActionsId",
                principalTable: "ProcessActions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessActionConditions_ProcessActions_ProcessActionId",
                table: "ProcessActionConditions",
                column: "ProcessActionId",
                principalTable: "ProcessActions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProcessActionConditions_Apis_ConditionedApiId",
                table: "ProcessActionConditions");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessActionConditions_ProcessEntries_ConditionedProcessEnt~",
                table: "ProcessActionConditions");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessActionConditions_ProcessActions_ProcessActionId",
                table: "ProcessActionConditions");

            migrationBuilder.DropTable(
                name: "ApiRequestParameters");

            migrationBuilder.DropTable(
                name: "ApiResponseParameters");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "DeveloperLogs");

            migrationBuilder.DropTable(
                name: "DocumentInProcessEntryAnswers");

            migrationBuilder.DropTable(
                name: "MuellifGroupMuellifGroupType");

            migrationBuilder.DropTable(
                name: "MuellifMuellifGroup");

            migrationBuilder.DropTable(
                name: "MuellifMuellifType");

            migrationBuilder.DropTable(
                name: "MuellifWebUser");

            migrationBuilder.DropTable(
                name: "NotificationProcessAction");

            migrationBuilder.DropTable(
                name: "NotificationProcessRole");

            migrationBuilder.DropTable(
                name: "PePsConnections");

            migrationBuilder.DropTable(
                name: "PersonProcessRole");

            migrationBuilder.DropTable(
                name: "ProcessActionHistoryEntries");

            migrationBuilder.DropTable(
                name: "ProcessProcessEntry");

            migrationBuilder.DropTable(
                name: "ProcessStepProcessStepAuthorization");

            migrationBuilder.DropTable(
                name: "RoleWebUser");

            migrationBuilder.DropTable(
                name: "Signatures");

            migrationBuilder.DropTable(
                name: "ProcessEntryAnswers");

            migrationBuilder.DropTable(
                name: "MuellifGroupTypes");

            migrationBuilder.DropTable(
                name: "Muellifs");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "ProcessStepAuthorizations");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "ProcessApplications");

            migrationBuilder.DropTable(
                name: "Apis");

            migrationBuilder.DropTable(
                name: "ProcessEntries");

            migrationBuilder.DropTable(
                name: "ProcessRoles");

            migrationBuilder.DropTable(
                name: "WebUsers");

            migrationBuilder.DropTable(
                name: "MuellifGroups");

            migrationBuilder.DropTable(
                name: "MuellifTypes");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "ProcessActions");

            migrationBuilder.DropTable(
                name: "ProcessActionConditions");

            migrationBuilder.DropTable(
                name: "ProcessSteps");

            migrationBuilder.DropTable(
                name: "ProcessStepTypes");

            migrationBuilder.DropTable(
                name: "Processes");
        }
    }
}
