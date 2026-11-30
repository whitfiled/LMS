using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261130125424_InitialSqlServer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Folders",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                ParentFolderId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                Position = table.Column<int>(type: "int", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                Locked = table.Column<bool>(type: "bit", nullable: true),
                LockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UnlockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Folders", x => x.Id);
                table.ForeignKey(
                    name: "FK_Folders_Folders_ParentFolderId",
                    column: x => x.ParentFolderId,
                    principalTable: "Folders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LearningOutcomeGroups",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: true),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                VendorGuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                LearningOutcomeGroupId = table.Column<long>(type: "bigint", nullable: true),
                RootLearningOutcomeGroupId = table.Column<long>(type: "bigint", nullable: true),
                SourceOutcomeGroupId = table.Column<long>(type: "bigint", nullable: true),
                OutcomeImportId = table.Column<long>(type: "bigint", nullable: true),
                ArchivedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LearningOutcomeGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_LearningOutcomeGroups_LearningOutcomeGroups_LearningOutcomeGroupId",
                    column: x => x.LearningOutcomeGroupId,
                    principalTable: "LearningOutcomeGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeGroups_LearningOutcomeGroups_RootLearningOutcomeGroupId",
                    column: x => x.RootLearningOutcomeGroupId,
                    principalTable: "LearningOutcomeGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeGroups_LearningOutcomeGroups_SourceOutcomeGroupId",
                    column: x => x.SourceOutcomeGroupId,
                    principalTable: "LearningOutcomeGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LearningOutcomes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: true),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                RootAccountIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ShortDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DisplayName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                VendorGuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CalculationMethod = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                CalculationInt = table.Column<short>(type: "smallint", nullable: true),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OutcomeImportId = table.Column<long>(type: "bigint", nullable: true),
                CopiedFromOutcomeId = table.Column<long>(type: "bigint", nullable: true),
                ArchivedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LearningOutcomes", x => x.Id);
                table.ForeignKey(
                    name: "FK_LearningOutcomes_LearningOutcomes_CopiedFromOutcomeId",
                    column: x => x.CopiedFromOutcomeId,
                    principalTable: "LearningOutcomes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Category = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Subject = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                SortableName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Locale = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                TimeZone = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                Pronouns = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GradingStandards",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                PointsBased = table.Column<bool>(type: "bit", nullable: false),
                ScalingFactor = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                UsageCount = table.Column<int>(type: "int", nullable: true),
                Version = table.Column<int>(type: "int", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GradingStandards", x => x.Id);
                table.ForeignKey(
                    name: "FK_GradingStandards_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                ParentAccountId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                GradingStandardId = table.Column<long>(type: "bigint", nullable: true),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                DefaultLocale = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                DefaultTimeZone = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Accounts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Accounts_Accounts_ParentAccountId",
                    column: x => x.ParentAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Accounts_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Accounts_GradingStandards_GradingStandardId",
                    column: x => x.GradingStandardId,
                    principalTable: "GradingStandards",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "AssessmentQuestionBanks",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: true),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AssessmentQuestionBanks", x => x.Id);
                table.ForeignKey(
                    name: "FK_AssessmentQuestionBanks_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AssignmentGroups",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                DefaultAssignmentName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Rules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                AssignmentWeightingScheme = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                GroupWeight = table.Column<double>(type: "float", nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AssignmentGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_AssignmentGroups_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Attachments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                FolderId = table.Column<long>(type: "bigint", nullable: true),
                RootAttachmentId = table.Column<long>(type: "bigint", nullable: true),
                ReplacementAttachmentId = table.Column<long>(type: "bigint", nullable: true),
                Filename = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                DisplayName = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Size = table.Column<long>(type: "bigint", nullable: true),
                Position = table.Column<int>(type: "int", nullable: false),
                Namespace = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Category = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                VisibilityLevel = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                FileState = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                Locked = table.Column<bool>(type: "bit", nullable: true),
                LockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UnlockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Attachments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Attachments_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attachments_Attachments_ReplacementAttachmentId",
                    column: x => x.ReplacementAttachmentId,
                    principalTable: "Attachments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attachments_Attachments_RootAttachmentId",
                    column: x => x.RootAttachmentId,
                    principalTable: "Attachments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attachments_Folders_FolderId",
                    column: x => x.FolderId,
                    principalTable: "Folders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attachments_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AuthenticationProviders",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccountId = table.Column<long>(type: "bigint", nullable: false),
                AuthType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Position = table.Column<int>(type: "int", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuthenticationProviders", x => x.Id);
                table.ForeignKey(
                    name: "FK_AuthenticationProviders_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ContextModules",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                ClonedItemId = table.Column<long>(type: "bigint", nullable: true),
                RequireSequentialProgress = table.Column<bool>(type: "bit", nullable: true),
                RequirementCount = table.Column<int>(type: "int", nullable: true),
                CompletionEvents = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UnlockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContextModules", x => x.Id);
                table.ForeignKey(
                    name: "FK_ContextModules_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CustomGradeStatuses",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                CreatedById = table.Column<long>(type: "bigint", nullable: false),
                DeletedById = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Color = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Icon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                AppliesToSubmissions = table.Column<bool>(type: "bit", nullable: false),
                AppliesToFinalGrade = table.Column<bool>(type: "bit", nullable: false),
                AllowFinalGradeValue = table.Column<bool>(type: "bit", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomGradeStatuses", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomGradeStatuses_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomGradeStatuses_Users_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomGradeStatuses_Users_DeletedById",
                    column: x => x.DeletedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GroupCategories",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Role = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                SelfSignup = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                GroupLimit = table.Column<int>(type: "int", nullable: true),
                AutoLeader = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                SisBatchId = table.Column<long>(type: "bigint", nullable: true),
                NonCollaborative = table.Column<bool>(type: "bit", nullable: false),
                SelfSignupEndAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupCategories", x => x.Id);
                table.ForeignKey(
                    name: "FK_GroupCategories_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccountId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                BaseRoleType = table.Column<int>(type: "int", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
                table.ForeignKey(
                    name: "FK_Roles_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Roles_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Rubrics",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                RubricId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PointsPossible = table.Column<double>(type: "float", nullable: true),
                Reusable = table.Column<bool>(type: "bit", nullable: true),
                ReadOnly = table.Column<bool>(type: "bit", nullable: true),
                Public = table.Column<bool>(type: "bit", nullable: true),
                FreeFormCriterionComments = table.Column<bool>(type: "bit", nullable: true),
                HideScoreTotal = table.Column<bool>(type: "bit", nullable: true),
                HidePoints = table.Column<bool>(type: "bit", nullable: false),
                RatingOrder = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                ButtonDisplay = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                AssociationCount = table.Column<int>(type: "int", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rubrics", x => x.Id);
                table.ForeignKey(
                    name: "FK_Rubrics_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Rubrics_Rubrics_RubricId",
                    column: x => x.RubricId,
                    principalTable: "Rubrics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Rubrics_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Wikis",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                FrontPageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                HasNoFrontPage = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Wikis", x => x.Id);
                table.ForeignKey(
                    name: "FK_Wikis_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AssessmentQuestionBankUsers",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AssessmentQuestionBankId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AssessmentQuestionBankUsers", x => x.Id);
                table.ForeignKey(
                    name: "FK_AssessmentQuestionBankUsers_AssessmentQuestionBanks_AssessmentQuestionBankId",
                    column: x => x.AssessmentQuestionBankId,
                    principalTable: "AssessmentQuestionBanks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AssessmentQuestionBankUsers_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AssessmentQuestions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AssessmentQuestionBankId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                QuestionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AssessmentQuestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_AssessmentQuestions_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AssessmentQuestions_AssessmentQuestionBanks_AssessmentQuestionBankId",
                    column: x => x.AssessmentQuestionBankId,
                    principalTable: "AssessmentQuestionBanks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ContentTags",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                ContentId = table.Column<long>(type: "bigint", nullable: true),
                ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                LearningOutcomeId = table.Column<long>(type: "bigint", nullable: true),
                MasteryScore = table.Column<double>(type: "float", nullable: true),
                RubricAssociationId = table.Column<long>(type: "bigint", nullable: true),
                AssociatedAssetId = table.Column<long>(type: "bigint", nullable: true),
                AssociatedAssetType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                ContextModuleId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Tag = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TagType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Position = table.Column<int>(type: "int", nullable: true),
                Indent = table.Column<int>(type: "int", nullable: true),
                NewTab = table.Column<bool>(type: "bit", nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContentTags", x => x.Id);
                table.ForeignKey(
                    name: "FK_ContentTags_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ContentTags_ContextModules_ContextModuleId",
                    column: x => x.ContextModuleId,
                    principalTable: "ContextModules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ContentTags_LearningOutcomes_LearningOutcomeId",
                    column: x => x.LearningOutcomeId,
                    principalTable: "LearningOutcomes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ContextModuleProgressions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextModuleId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Collapsed = table.Column<bool>(type: "bit", nullable: true),
                Current = table.Column<bool>(type: "bit", nullable: true),
                CurrentPosition = table.Column<int>(type: "int", nullable: true),
                LockVersion = table.Column<int>(type: "int", nullable: false),
                CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EvaluatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContextModuleProgressions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ContextModuleProgressions_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ContextModuleProgressions_ContextModules_ContextModuleId",
                    column: x => x.ContextModuleId,
                    principalTable: "ContextModules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ContextModuleProgressions_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Assignments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                AssignmentGroupId = table.Column<long>(type: "bigint", nullable: true),
                GroupCategoryId = table.Column<long>(type: "bigint", nullable: true),
                GradingStandardId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                DueAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UnlockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PointsPossible = table.Column<double>(type: "float", nullable: true),
                GradingType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                SubmissionTypes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                AllowedAttempts = table.Column<int>(type: "int", nullable: true),
                AllDay = table.Column<bool>(type: "bit", nullable: false),
                AllDayDate = table.Column<DateOnly>(type: "date", nullable: true),
                TimeZoneEdited = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                PeerReviews = table.Column<bool>(type: "bit", nullable: false),
                AutomaticPeerReviews = table.Column<bool>(type: "bit", nullable: false),
                PeerReviewsAssigned = table.Column<bool>(type: "bit", nullable: false),
                PeerReviewCount = table.Column<int>(type: "int", nullable: true),
                PeerReviewsDueAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                AnonymousPeerReviews = table.Column<bool>(type: "bit", nullable: false),
                GradeGroupStudentsIndividually = table.Column<bool>(type: "bit", nullable: false),
                OnlyVisibleToOverrides = table.Column<bool>(type: "bit", nullable: false),
                OmitFromFinalGrade = table.Column<bool>(type: "bit", nullable: false),
                HideInGradebook = table.Column<bool>(type: "bit", nullable: false),
                PostToSis = table.Column<bool>(type: "bit", nullable: false),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IntegrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Assignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Assignments_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Assignments_AssignmentGroups_AssignmentGroupId",
                    column: x => x.AssignmentGroupId,
                    principalTable: "AssignmentGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Assignments_GradingStandards_GradingStandardId",
                    column: x => x.GradingStandardId,
                    principalTable: "GradingStandards",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Assignments_GroupCategories_GroupCategoryId",
                    column: x => x.GroupCategoryId,
                    principalTable: "GroupCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AccountUsers",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccountId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                RoleId = table.Column<long>(type: "bigint", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountUsers", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccountUsers_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AccountUsers_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AccountUsers_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RubricAssociations",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RubricId = table.Column<long>(type: "bigint", nullable: false),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                AssociationId = table.Column<long>(type: "bigint", nullable: false),
                AssociationType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                UseForGrading = table.Column<bool>(type: "bit", nullable: true),
                SummaryData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Purpose = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                HideScoreTotal = table.Column<bool>(type: "bit", nullable: true),
                HidePoints = table.Column<bool>(type: "bit", nullable: true),
                Bookmarked = table.Column<bool>(type: "bit", nullable: true),
                HideOutcomeResults = table.Column<bool>(type: "bit", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RubricAssociations", x => x.Id);
                table.ForeignKey(
                    name: "FK_RubricAssociations_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricAssociations_Rubrics_RubricId",
                    column: x => x.RubricId,
                    principalTable: "Rubrics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RubricCriteria",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RubricId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                LearningOutcomeId = table.Column<long>(type: "bigint", nullable: true),
                CreatedById = table.Column<long>(type: "bigint", nullable: false),
                DeletedById = table.Column<long>(type: "bigint", nullable: true),
                Order = table.Column<int>(type: "int", nullable: false),
                Points = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                MasteryPoints = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                LongDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CriterionUseRange = table.Column<bool>(type: "bit", nullable: false),
                IgnoreForScoring = table.Column<bool>(type: "bit", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RubricCriteria", x => x.Id);
                table.ForeignKey(
                    name: "FK_RubricCriteria_LearningOutcomes_LearningOutcomeId",
                    column: x => x.LearningOutcomeId,
                    principalTable: "LearningOutcomes",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_RubricCriteria_Rubrics_RubricId",
                    column: x => x.RubricId,
                    principalTable: "Rubrics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricCriteria_Users_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricCriteria_Users_DeletedById",
                    column: x => x.DeletedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Groups",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                AccountId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GroupCategoryId = table.Column<long>(type: "bigint", nullable: true),
                WikiId = table.Column<long>(type: "bigint", nullable: true),
                LeaderId = table.Column<long>(type: "bigint", nullable: true),
                AvatarAttachmentId = table.Column<long>(type: "bigint", nullable: true),
                MaxMembership = table.Column<int>(type: "int", nullable: true),
                IsPublic = table.Column<bool>(type: "bit", nullable: true),
                JoinLevel = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                DefaultView = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                StorageQuota = table.Column<long>(type: "bigint", nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                SisBatchId = table.Column<long>(type: "bigint", nullable: true),
                LtiContextId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                NonCollaborative = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Groups", x => x.Id);
                table.ForeignKey(
                    name: "FK_Groups_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Groups_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Groups_GroupCategories_GroupCategoryId",
                    column: x => x.GroupCategoryId,
                    principalTable: "GroupCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Groups_Wikis_WikiId",
                    column: x => x.WikiId,
                    principalTable: "Wikis",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WikiPages",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                WikiId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                EditingRoles = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                RevisedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PublishAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                TodoDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WikiPages", x => x.Id);
                table.ForeignKey(
                    name: "FK_WikiPages_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WikiPages_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WikiPages_Wikis_WikiId",
                    column: x => x.WikiId,
                    principalTable: "Wikis",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LearningOutcomeResults",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: true),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AssociationId = table.Column<long>(type: "bigint", nullable: true),
                AssociationType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                ContentTagId = table.Column<long>(type: "bigint", nullable: true),
                LearningOutcomeId = table.Column<long>(type: "bigint", nullable: true),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                ArtifactId = table.Column<long>(type: "bigint", nullable: true),
                ArtifactType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                AssociatedAssetId = table.Column<long>(type: "bigint", nullable: true),
                AssociatedAssetType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                UserUuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Score = table.Column<double>(type: "float", nullable: true),
                Possible = table.Column<double>(type: "float", nullable: true),
                OriginalScore = table.Column<double>(type: "float", nullable: true),
                OriginalPossible = table.Column<double>(type: "float", nullable: true),
                Percent = table.Column<double>(type: "float", nullable: true),
                Mastery = table.Column<bool>(type: "bit", nullable: true),
                OriginalMastery = table.Column<bool>(type: "bit", nullable: true),
                Attempt = table.Column<int>(type: "int", nullable: true),
                AssessedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SubmittedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                HidePoints = table.Column<bool>(type: "bit", nullable: false),
                Hidden = table.Column<bool>(type: "bit", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LearningOutcomeResults", x => x.Id);
                table.ForeignKey(
                    name: "FK_LearningOutcomeResults_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeResults_ContentTags_ContentTagId",
                    column: x => x.ContentTagId,
                    principalTable: "ContentTags",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeResults_LearningOutcomes_LearningOutcomeId",
                    column: x => x.LearningOutcomeId,
                    principalTable: "LearningOutcomes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeResults_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DiscussionTopics",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                EditorId = table.Column<long>(type: "bigint", nullable: true),
                AssignmentId = table.Column<long>(type: "bigint", nullable: true),
                AttachmentId = table.Column<long>(type: "bigint", nullable: true),
                RootTopicId = table.Column<long>(type: "bigint", nullable: true),
                GroupCategoryId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DiscussionType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ContextCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                AnonymousState = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                ReplyToEntryRequiredCount = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                CouldBeLocked = table.Column<bool>(type: "bit", nullable: false),
                RequireInitialPost = table.Column<bool>(type: "bit", nullable: false),
                Pinned = table.Column<bool>(type: "bit", nullable: false),
                Locked = table.Column<bool>(type: "bit", nullable: false),
                AllowRating = table.Column<bool>(type: "bit", nullable: false),
                OnlyGradersCanRate = table.Column<bool>(type: "bit", nullable: false),
                SortByRating = table.Column<bool>(type: "bit", nullable: false),
                IsSectionSpecific = table.Column<bool>(type: "bit", nullable: false),
                OnlyVisibleToOverrides = table.Column<bool>(type: "bit", nullable: false),
                IsAnonymousAuthor = table.Column<bool>(type: "bit", nullable: false),
                SortOrderLocked = table.Column<bool>(type: "bit", nullable: false),
                Expanded = table.Column<bool>(type: "bit", nullable: false),
                ExpandedLocked = table.Column<bool>(type: "bit", nullable: false),
                LastReplyAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DelayedPostAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PostedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UnlockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EditedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                TodoDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiscussionTopics", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_Assignments_AssignmentId",
                    column: x => x.AssignmentId,
                    principalTable: "Assignments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_Attachments_AttachmentId",
                    column: x => x.AttachmentId,
                    principalTable: "Attachments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_DiscussionTopics_RootTopicId",
                    column: x => x.RootTopicId,
                    principalTable: "DiscussionTopics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_GroupCategories_GroupCategoryId",
                    column: x => x.GroupCategoryId,
                    principalTable: "GroupCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_Users_EditorId",
                    column: x => x.EditorId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionTopics_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Quizzes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContextId = table.Column<long>(type: "bigint", nullable: false),
                ContextType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                AssignmentId = table.Column<long>(type: "bigint", nullable: true),
                AssignmentGroupId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                QuizData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PointsPossible = table.Column<double>(type: "float", nullable: true),
                TimeLimit = table.Column<int>(type: "int", nullable: true),
                AllowedAttempts = table.Column<int>(type: "int", nullable: true),
                QuestionCount = table.Column<int>(type: "int", nullable: true),
                UnpublishedQuestionCount = table.Column<int>(type: "int", nullable: true),
                QuizType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ScoringPolicy = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                HideResults = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                AccessCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IpFilter = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                ShuffleAnswers = table.Column<bool>(type: "bit", nullable: false),
                CouldBeLocked = table.Column<bool>(type: "bit", nullable: false),
                AnonymousSubmissions = table.Column<bool>(type: "bit", nullable: false),
                OneQuestionAtATime = table.Column<bool>(type: "bit", nullable: false),
                CantGoBack = table.Column<bool>(type: "bit", nullable: false),
                OnlyVisibleToOverrides = table.Column<bool>(type: "bit", nullable: false),
                OneTimeResults = table.Column<bool>(type: "bit", nullable: false),
                ShowCorrectAnswersLastAttempt = table.Column<bool>(type: "bit", nullable: false),
                DisableTimerAutosubmission = table.Column<bool>(type: "bit", nullable: false),
                RequireLockdownBrowser = table.Column<bool>(type: "bit", nullable: false),
                RequireLockdownBrowserForResults = table.Column<bool>(type: "bit", nullable: false),
                RequireLockdownBrowserMonitor = table.Column<bool>(type: "bit", nullable: false),
                ShowCorrectAnswers = table.Column<bool>(type: "bit", nullable: false),
                DueAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UnlockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PublishedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LastEditedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ShowCorrectAnswersAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                HideCorrectAnswersAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Quizzes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Quizzes_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Quizzes_AssignmentGroups_AssignmentGroupId",
                    column: x => x.AssignmentGroupId,
                    principalTable: "AssignmentGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Quizzes_Assignments_AssignmentId",
                    column: x => x.AssignmentId,
                    principalTable: "Assignments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RubricAssessments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RubricId = table.Column<long>(type: "bigint", nullable: false),
                RubricAssociationId = table.Column<long>(type: "bigint", nullable: true),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                AssessorId = table.Column<long>(type: "bigint", nullable: true),
                ArtifactId = table.Column<long>(type: "bigint", nullable: false),
                ArtifactType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ArtifactAttempt = table.Column<int>(type: "int", nullable: true),
                AssessmentType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Score = table.Column<double>(type: "float", nullable: true),
                HidePoints = table.Column<bool>(type: "bit", nullable: false),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RubricAssessments", x => x.Id);
                table.ForeignKey(
                    name: "FK_RubricAssessments_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricAssessments_RubricAssociations_RubricAssociationId",
                    column: x => x.RubricAssociationId,
                    principalTable: "RubricAssociations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricAssessments_Rubrics_RubricId",
                    column: x => x.RubricId,
                    principalTable: "Rubrics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricAssessments_Users_AssessorId",
                    column: x => x.AssessorId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RubricAssessments_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GroupMemberships",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GroupId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                SisBatchId = table.Column<long>(type: "bigint", nullable: true),
                Moderator = table.Column<bool>(type: "bit", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupMemberships", x => x.Id);
                table.ForeignKey(
                    name: "FK_GroupMemberships_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GroupMemberships_Groups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "Groups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GroupMemberships_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LearningOutcomeQuestionResults",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LearningOutcomeResultId = table.Column<long>(type: "bigint", nullable: true),
                LearningOutcomeId = table.Column<long>(type: "bigint", nullable: true),
                AssociatedAssetId = table.Column<long>(type: "bigint", nullable: true),
                AssociatedAssetType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Score = table.Column<double>(type: "float", nullable: true),
                Possible = table.Column<double>(type: "float", nullable: true),
                Percent = table.Column<double>(type: "float", nullable: true),
                OriginalScore = table.Column<double>(type: "float", nullable: true),
                OriginalPossible = table.Column<double>(type: "float", nullable: true),
                Mastery = table.Column<bool>(type: "bit", nullable: true),
                OriginalMastery = table.Column<bool>(type: "bit", nullable: true),
                Attempt = table.Column<int>(type: "int", nullable: true),
                AssessedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SubmittedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LearningOutcomeQuestionResults", x => x.Id);
                table.ForeignKey(
                    name: "FK_LearningOutcomeQuestionResults_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeQuestionResults_LearningOutcomeResults_LearningOutcomeResultId",
                    column: x => x.LearningOutcomeResultId,
                    principalTable: "LearningOutcomeResults",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LearningOutcomeQuestionResults_LearningOutcomes_LearningOutcomeId",
                    column: x => x.LearningOutcomeId,
                    principalTable: "LearningOutcomes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DiscussionEntries",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscussionTopicId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                EditorId = table.Column<long>(type: "bigint", nullable: true),
                AttachmentId = table.Column<long>(type: "bigint", nullable: true),
                ParentId = table.Column<long>(type: "bigint", nullable: true),
                RootEntryId = table.Column<long>(type: "bigint", nullable: true),
                QuotedEntryId = table.Column<long>(type: "bigint", nullable: true),
                PinnedById = table.Column<long>(type: "bigint", nullable: true),
                Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                PinType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                LtiId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Depth = table.Column<int>(type: "int", nullable: true),
                RatingCount = table.Column<int>(type: "int", nullable: true),
                RatingSum = table.Column<int>(type: "int", nullable: true),
                Legacy = table.Column<bool>(type: "bit", nullable: false),
                IncludeReplyPreview = table.Column<bool>(type: "bit", nullable: false),
                IsAnonymousAuthor = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EditedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiscussionEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_Attachments_AttachmentId",
                    column: x => x.AttachmentId,
                    principalTable: "Attachments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_DiscussionEntries_ParentId",
                    column: x => x.ParentId,
                    principalTable: "DiscussionEntries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_DiscussionEntries_QuotedEntryId",
                    column: x => x.QuotedEntryId,
                    principalTable: "DiscussionEntries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_DiscussionEntries_RootEntryId",
                    column: x => x.RootEntryId,
                    principalTable: "DiscussionEntries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_DiscussionTopics_DiscussionTopicId",
                    column: x => x.DiscussionTopicId,
                    principalTable: "DiscussionTopics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_Users_EditorId",
                    column: x => x.EditorId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_Users_PinnedById",
                    column: x => x.PinnedById,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DiscussionEntries_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "QuizGroups",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuizId = table.Column<long>(type: "bigint", nullable: false),
                AssessmentQuestionBankId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                PickCount = table.Column<int>(type: "int", nullable: true),
                QuestionPoints = table.Column<double>(type: "float", nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuizGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuizGroups_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizGroups_AssessmentQuestionBanks_AssessmentQuestionBankId",
                    column: x => x.AssessmentQuestionBankId,
                    principalTable: "AssessmentQuestionBanks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizGroups_Quizzes_QuizId",
                    column: x => x.QuizId,
                    principalTable: "Quizzes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "QuizQuestions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuizId = table.Column<long>(type: "bigint", nullable: false),
                QuizGroupId = table.Column<long>(type: "bigint", nullable: true),
                AssessmentQuestionId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                QuestionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AssessmentQuestionVersion = table.Column<int>(type: "int", nullable: true),
                Position = table.Column<int>(type: "int", nullable: true),
                DuplicateIndex = table.Column<int>(type: "int", nullable: true),
                MigrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuizQuestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuizQuestions_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizQuestions_AssessmentQuestions_AssessmentQuestionId",
                    column: x => x.AssessmentQuestionId,
                    principalTable: "AssessmentQuestions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizQuestions_QuizGroups_QuizGroupId",
                    column: x => x.QuizGroupId,
                    principalTable: "QuizGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizQuestions_Quizzes_QuizId",
                    column: x => x.QuizId,
                    principalTable: "Quizzes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CommunicationChannels",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                PseudonymId = table.Column<long>(type: "bigint", nullable: true),
                Path = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                PathType = table.Column<int>(type: "int", nullable: false),
                Position = table.Column<int>(type: "int", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommunicationChannels", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommunicationChannels_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "NotificationPolicies",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CommunicationChannelId = table.Column<long>(type: "bigint", nullable: false),
                NotificationId = table.Column<long>(type: "bigint", nullable: false),
                Frequency = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NotificationPolicies", x => x.Id);
                table.ForeignKey(
                    name: "FK_NotificationPolicies_CommunicationChannels_CommunicationChannelId",
                    column: x => x.CommunicationChannelId,
                    principalTable: "CommunicationChannels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_NotificationPolicies_Notifications_NotificationId",
                    column: x => x.NotificationId,
                    principalTable: "Notifications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Pseudonyms",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                AccountId = table.Column<long>(type: "bigint", nullable: false),
                AuthenticationProviderId = table.Column<long>(type: "bigint", nullable: true),
                UniqueId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                SisUserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IntegrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                DeclaredUserType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CommunicationChannelId = table.Column<long>(type: "bigint", nullable: true),
                SisCommunicationChannelId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pseudonyms", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pseudonyms_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Pseudonyms_AuthenticationProviders_AuthenticationProviderId",
                    column: x => x.AuthenticationProviderId,
                    principalTable: "AuthenticationProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Pseudonyms_CommunicationChannels_CommunicationChannelId",
                    column: x => x.CommunicationChannelId,
                    principalTable: "CommunicationChannels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Pseudonyms_CommunicationChannels_SisCommunicationChannelId",
                    column: x => x.SisCommunicationChannelId,
                    principalTable: "CommunicationChannels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Pseudonyms_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccountId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                EnrollmentTermId = table.Column<long>(type: "bigint", nullable: false),
                GradingStandardId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                CourseCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IntegrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                SyllabusBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Locale = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                TimeZone = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                StartAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ConcludeAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RestrictEnrollmentsToCourseDates = table.Column<bool>(type: "bit", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WikiId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.Id);
                table.ForeignKey(
                    name: "FK_Courses_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Courses_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Courses_GradingStandards_GradingStandardId",
                    column: x => x.GradingStandardId,
                    principalTable: "GradingStandards",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Courses_Wikis_WikiId",
                    column: x => x.WikiId,
                    principalTable: "Wikis",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GradingPeriodGroups",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccountId = table.Column<long>(type: "bigint", nullable: true),
                CourseId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Weighted = table.Column<bool>(type: "bit", nullable: true),
                DisplayTotalsForAllGradingPeriods = table.Column<bool>(type: "bit", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GradingPeriodGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_GradingPeriodGroups_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GradingPeriodGroups_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LatePolicies",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                MissingSubmissionDeductionEnabled = table.Column<bool>(type: "bit", nullable: false),
                MissingSubmissionDeduction = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                LateSubmissionDeductionEnabled = table.Column<bool>(type: "bit", nullable: false),
                LateSubmissionDeduction = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                LateSubmissionInterval = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                LateSubmissionMinimumPercentEnabled = table.Column<bool>(type: "bit", nullable: false),
                LateSubmissionMinimumPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LatePolicies", x => x.Id);
                table.ForeignKey(
                    name: "FK_LatePolicies_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PostPolicies",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseId = table.Column<long>(type: "bigint", nullable: true),
                AssignmentId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                PostManually = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PostPolicies", x => x.Id);
                table.ForeignKey(
                    name: "FK_PostPolicies_Assignments_AssignmentId",
                    column: x => x.AssignmentId,
                    principalTable: "Assignments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PostPolicies_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EnrollmentTerms",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                GradingPeriodGroupId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                StartAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EndAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EnrollmentTerms", x => x.Id);
                table.ForeignKey(
                    name: "FK_EnrollmentTerms_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EnrollmentTerms_GradingPeriodGroups_GradingPeriodGroupId",
                    column: x => x.GradingPeriodGroupId,
                    principalTable: "GradingPeriodGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GradingPeriods",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GradingPeriodGroupId = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                StartDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EndDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CloseDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Weight = table.Column<double>(type: "float", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GradingPeriods", x => x.Id);
                table.ForeignKey(
                    name: "FK_GradingPeriods_GradingPeriodGroups_GradingPeriodGroupId",
                    column: x => x.GradingPeriodGroupId,
                    principalTable: "GradingPeriodGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CourseSections",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                EnrollmentTermId = table.Column<long>(type: "bigint", nullable: true),
                NonxlistCourseId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                SisSourceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IntegrationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                DefaultSection = table.Column<bool>(type: "bit", nullable: false),
                StartAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EndAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RestrictEnrollmentsToSectionDates = table.Column<bool>(type: "bit", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CourseSections", x => x.Id);
                table.ForeignKey(
                    name: "FK_CourseSections_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CourseSections_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CourseSections_Courses_NonxlistCourseId",
                    column: x => x.NonxlistCourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CourseSections_EnrollmentTerms_EnrollmentTermId",
                    column: x => x.EnrollmentTermId,
                    principalTable: "EnrollmentTerms",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Enrollments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Uuid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                CourseId = table.Column<long>(type: "bigint", nullable: false),
                CourseSectionId = table.Column<long>(type: "bigint", nullable: false),
                RootAccountId = table.Column<long>(type: "bigint", nullable: false),
                RoleId = table.Column<long>(type: "bigint", nullable: false),
                SisPseudonymId = table.Column<long>(type: "bigint", nullable: true),
                AssociatedUserId = table.Column<long>(type: "bigint", nullable: true),
                SelfEnrolled = table.Column<bool>(type: "bit", nullable: false),
                LimitPrivilegesToCourseSection = table.Column<bool>(type: "bit", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                StartAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EndAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Enrollments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Enrollments_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Enrollments_CourseSections_CourseSectionId",
                    column: x => x.CourseSectionId,
                    principalTable: "CourseSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Enrollments_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Enrollments_Pseudonyms_SisPseudonymId",
                    column: x => x.SisPseudonymId,
                    principalTable: "Pseudonyms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Enrollments_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Enrollments_Users_AssociatedUserId",
                    column: x => x.AssociatedUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Enrollments_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Scores",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EnrollmentId = table.Column<long>(type: "bigint", nullable: false),
                GradingPeriodId = table.Column<long>(type: "bigint", nullable: true),
                AssignmentGroupId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                CustomGradeStatusId = table.Column<long>(type: "bigint", nullable: true),
                CourseScore = table.Column<bool>(type: "bit", nullable: false),
                CurrentScore = table.Column<double>(type: "float", nullable: true),
                FinalScore = table.Column<double>(type: "float", nullable: true),
                UnpostedCurrentScore = table.Column<double>(type: "float", nullable: true),
                UnpostedFinalScore = table.Column<double>(type: "float", nullable: true),
                CurrentPoints = table.Column<double>(type: "float", nullable: true),
                UnpostedCurrentPoints = table.Column<double>(type: "float", nullable: true),
                FinalPoints = table.Column<double>(type: "float", nullable: true),
                UnpostedFinalPoints = table.Column<double>(type: "float", nullable: true),
                OverrideScore = table.Column<double>(type: "float", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Scores", x => x.Id);
                table.ForeignKey(
                    name: "FK_Scores_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Scores_AssignmentGroups_AssignmentGroupId",
                    column: x => x.AssignmentGroupId,
                    principalTable: "AssignmentGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Scores_CustomGradeStatuses_CustomGradeStatusId",
                    column: x => x.CustomGradeStatusId,
                    principalTable: "CustomGradeStatuses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Scores_Enrollments_EnrollmentId",
                    column: x => x.EnrollmentId,
                    principalTable: "Enrollments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Scores_GradingPeriods_GradingPeriodId",
                    column: x => x.GradingPeriodId,
                    principalTable: "GradingPeriods",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ScoreMetadata",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ScoreId = table.Column<long>(type: "bigint", nullable: false),
                CalculationDetails = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScoreMetadata", x => x.Id);
                table.ForeignKey(
                    name: "FK_ScoreMetadata_Scores_ScoreId",
                    column: x => x.ScoreId,
                    principalTable: "Scores",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "QuizSubmissionEvents",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuizSubmissionId = table.Column<long>(type: "bigint", nullable: false),
                Attempt = table.Column<int>(type: "int", nullable: false),
                EventType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                EventData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClientTimestamp = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuizSubmissionEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuizSubmissionEvents_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "QuizSubmissions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuizId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                SubmissionId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                QuizVersion = table.Column<int>(type: "int", nullable: true),
                Attempt = table.Column<int>(type: "int", nullable: true),
                ExtraAttempts = table.Column<int>(type: "int", nullable: true),
                ExtraTime = table.Column<int>(type: "int", nullable: true),
                Score = table.Column<double>(type: "float", nullable: true),
                KeptScore = table.Column<double>(type: "float", nullable: true),
                QuizPointsPossible = table.Column<double>(type: "float", nullable: true),
                ScoreBeforeRegrade = table.Column<double>(type: "float", nullable: true),
                FudgePoints = table.Column<int>(type: "int", nullable: true),
                QuizData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SubmissionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TemporaryUserCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                ValidationToken = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                ManuallyScored = table.Column<bool>(type: "bit", nullable: true),
                ManuallyUnlocked = table.Column<bool>(type: "bit", nullable: true),
                HasSeenResults = table.Column<bool>(type: "bit", nullable: true),
                WasPreview = table.Column<bool>(type: "bit", nullable: true),
                QuestionReferencesFixed = table.Column<bool>(type: "bit", nullable: true),
                StartedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EndAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                FinishedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuizSubmissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuizSubmissions_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizSubmissions_Quizzes_QuizId",
                    column: x => x.QuizId,
                    principalTable: "Quizzes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QuizSubmissions_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Submissions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AssignmentId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                CourseId = table.Column<long>(type: "bigint", nullable: false),
                GroupId = table.Column<long>(type: "bigint", nullable: true),
                GradingPeriodId = table.Column<long>(type: "bigint", nullable: true),
                CustomGradeStatusId = table.Column<long>(type: "bigint", nullable: true),
                QuizSubmissionId = table.Column<long>(type: "bigint", nullable: true),
                RootAccountId = table.Column<long>(type: "bigint", nullable: true),
                GraderId = table.Column<long>(type: "bigint", nullable: true),
                AttachmentId = table.Column<long>(type: "bigint", nullable: true),
                AttachmentIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SubmissionType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                Attempt = table.Column<int>(type: "int", nullable: true),
                ExtraAttempts = table.Column<int>(type: "int", nullable: true),
                Grade = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Score = table.Column<double>(type: "float", nullable: true),
                PublishedGrade = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                PublishedScore = table.Column<double>(type: "float", nullable: true),
                Feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PublishedFeedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                StudentEnteredScore = table.Column<double>(type: "float", nullable: true),
                GradeMatchesCurrentSubmission = table.Column<bool>(type: "bit", nullable: true),
                Excused = table.Column<bool>(type: "bit", nullable: true),
                GradedAnonymously = table.Column<bool>(type: "bit", nullable: true),
                SubmittedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                GradedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PostedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CachedDueDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LatePolicyStatus = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                PointsDeducted = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                SecondsLateOverride = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                WorkflowState = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Submissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Submissions_Accounts_RootAccountId",
                    column: x => x.RootAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_Assignments_AssignmentId",
                    column: x => x.AssignmentId,
                    principalTable: "Assignments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_Attachments_AttachmentId",
                    column: x => x.AttachmentId,
                    principalTable: "Attachments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_CustomGradeStatuses_CustomGradeStatusId",
                    column: x => x.CustomGradeStatusId,
                    principalTable: "CustomGradeStatuses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_GradingPeriods_GradingPeriodId",
                    column: x => x.GradingPeriodId,
                    principalTable: "GradingPeriods",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_Groups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "Groups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_QuizSubmissions_QuizSubmissionId",
                    column: x => x.QuizSubmissionId,
                    principalTable: "QuizSubmissions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Submissions_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_GradingStandardId",
            table: "Accounts",
            column: "GradingStandardId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_ParentAccountId",
            table: "Accounts",
            column: "ParentAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_RootAccountId",
            table: "Accounts",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_Uuid",
            table: "Accounts",
            column: "Uuid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AccountUsers_AccountId_UserId",
            table: "AccountUsers",
            columns: new[] { "AccountId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AccountUsers_RoleId",
            table: "AccountUsers",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_AccountUsers_UserId",
            table: "AccountUsers",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AssessmentQuestionBanks_ContextType_ContextId",
            table: "AssessmentQuestionBanks",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_AssessmentQuestionBanks_RootAccountId",
            table: "AssessmentQuestionBanks",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_AssessmentQuestionBankUsers_AssessmentQuestionBankId",
            table: "AssessmentQuestionBankUsers",
            column: "AssessmentQuestionBankId");

        migrationBuilder.CreateIndex(
            name: "IX_AssessmentQuestionBankUsers_UserId",
            table: "AssessmentQuestionBankUsers",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AssessmentQuestions_AssessmentQuestionBankId_Position",
            table: "AssessmentQuestions",
            columns: new[] { "AssessmentQuestionBankId", "Position" });

        migrationBuilder.CreateIndex(
            name: "IX_AssessmentQuestions_RootAccountId",
            table: "AssessmentQuestions",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_AssignmentGroups_ContextType_ContextId",
            table: "AssignmentGroups",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_AssignmentGroups_RootAccountId",
            table: "AssignmentGroups",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_AssignmentGroupId",
            table: "Assignments",
            column: "AssignmentGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_ContextType_ContextId",
            table: "Assignments",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_GradingStandardId",
            table: "Assignments",
            column: "GradingStandardId");

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_GroupCategoryId",
            table: "Assignments",
            column: "GroupCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_RootAccountId",
            table: "Assignments",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_ContextType_ContextId",
            table: "Attachments",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_FolderId",
            table: "Attachments",
            column: "FolderId");

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_ReplacementAttachmentId",
            table: "Attachments",
            column: "ReplacementAttachmentId");

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_RootAccountId",
            table: "Attachments",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_RootAttachmentId",
            table: "Attachments",
            column: "RootAttachmentId");

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_UserId",
            table: "Attachments",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Attachments_Uuid",
            table: "Attachments",
            column: "Uuid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationProviders_AccountId",
            table: "AuthenticationProviders",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_CommunicationChannels_PseudonymId",
            table: "CommunicationChannels",
            column: "PseudonymId");

        migrationBuilder.CreateIndex(
            name: "IX_CommunicationChannels_UserId_Path",
            table: "CommunicationChannels",
            columns: new[] { "UserId", "Path" });

        migrationBuilder.CreateIndex(
            name: "IX_ContentTags_AssociatedAssetType_AssociatedAssetId",
            table: "ContentTags",
            columns: new[] { "AssociatedAssetType", "AssociatedAssetId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContentTags_ContextModuleId",
            table: "ContentTags",
            column: "ContextModuleId");

        migrationBuilder.CreateIndex(
            name: "IX_ContentTags_ContextType_ContextId",
            table: "ContentTags",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContentTags_LearningOutcomeId",
            table: "ContentTags",
            column: "LearningOutcomeId");

        migrationBuilder.CreateIndex(
            name: "IX_ContentTags_RootAccountId",
            table: "ContentTags",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_ContextModuleProgressions_ContextModuleId_UserId",
            table: "ContextModuleProgressions",
            columns: new[] { "ContextModuleId", "UserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ContextModuleProgressions_RootAccountId",
            table: "ContextModuleProgressions",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_ContextModuleProgressions_UserId",
            table: "ContextModuleProgressions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ContextModules_ContextType_ContextId",
            table: "ContextModules",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContextModules_RootAccountId",
            table: "ContextModules",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Courses_AccountId_CourseCode",
            table: "Courses",
            columns: new[] { "AccountId", "CourseCode" });

        migrationBuilder.CreateIndex(
            name: "IX_Courses_EnrollmentTermId",
            table: "Courses",
            column: "EnrollmentTermId");

        migrationBuilder.CreateIndex(
            name: "IX_Courses_GradingStandardId",
            table: "Courses",
            column: "GradingStandardId");

        migrationBuilder.CreateIndex(
            name: "IX_Courses_RootAccountId",
            table: "Courses",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Courses_Uuid",
            table: "Courses",
            column: "Uuid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Courses_WikiId",
            table: "Courses",
            column: "WikiId",
            unique: true,
            filter: "[WikiId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_CourseId",
            table: "CourseSections",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_EnrollmentTermId",
            table: "CourseSections",
            column: "EnrollmentTermId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_NonxlistCourseId",
            table: "CourseSections",
            column: "NonxlistCourseId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_RootAccountId",
            table: "CourseSections",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomGradeStatuses_CreatedById",
            table: "CustomGradeStatuses",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_CustomGradeStatuses_DeletedById",
            table: "CustomGradeStatuses",
            column: "DeletedById");

        migrationBuilder.CreateIndex(
            name: "IX_CustomGradeStatuses_RootAccountId",
            table: "CustomGradeStatuses",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_AttachmentId",
            table: "DiscussionEntries",
            column: "AttachmentId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_DiscussionTopicId",
            table: "DiscussionEntries",
            column: "DiscussionTopicId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_EditorId",
            table: "DiscussionEntries",
            column: "EditorId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_ParentId",
            table: "DiscussionEntries",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_PinnedById",
            table: "DiscussionEntries",
            column: "PinnedById");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_QuotedEntryId",
            table: "DiscussionEntries",
            column: "QuotedEntryId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_RootAccountId",
            table: "DiscussionEntries",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_RootEntryId",
            table: "DiscussionEntries",
            column: "RootEntryId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionEntries_UserId",
            table: "DiscussionEntries",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_AssignmentId",
            table: "DiscussionTopics",
            column: "AssignmentId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_AttachmentId",
            table: "DiscussionTopics",
            column: "AttachmentId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_ContextType_ContextId",
            table: "DiscussionTopics",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_EditorId",
            table: "DiscussionTopics",
            column: "EditorId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_GroupCategoryId",
            table: "DiscussionTopics",
            column: "GroupCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_RootAccountId",
            table: "DiscussionTopics",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_RootTopicId",
            table: "DiscussionTopics",
            column: "RootTopicId");

        migrationBuilder.CreateIndex(
            name: "IX_DiscussionTopics_UserId",
            table: "DiscussionTopics",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_AssociatedUserId",
            table: "Enrollments",
            column: "AssociatedUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_CourseId",
            table: "Enrollments",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_CourseSectionId",
            table: "Enrollments",
            column: "CourseSectionId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_RoleId",
            table: "Enrollments",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_RootAccountId",
            table: "Enrollments",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_SisPseudonymId",
            table: "Enrollments",
            column: "SisPseudonymId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_UserId",
            table: "Enrollments",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollments_Uuid",
            table: "Enrollments",
            column: "Uuid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EnrollmentTerms_GradingPeriodGroupId",
            table: "EnrollmentTerms",
            column: "GradingPeriodGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_EnrollmentTerms_RootAccountId",
            table: "EnrollmentTerms",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Folders_ContextType_ContextId",
            table: "Folders",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_Folders_ParentFolderId_Name",
            table: "Folders",
            columns: new[] { "ParentFolderId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_GradingPeriodGroups_AccountId",
            table: "GradingPeriodGroups",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_GradingPeriodGroups_CourseId",
            table: "GradingPeriodGroups",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_GradingPeriods_GradingPeriodGroupId",
            table: "GradingPeriods",
            column: "GradingPeriodGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_GradingStandards_ContextType_ContextId",
            table: "GradingStandards",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_GradingStandards_UserId",
            table: "GradingStandards",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupCategories_ContextType_ContextId",
            table: "GroupCategories",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_GroupCategories_RootAccountId",
            table: "GroupCategories",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupMemberships_GroupId_UserId",
            table: "GroupMemberships",
            columns: new[] { "GroupId", "UserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GroupMemberships_RootAccountId",
            table: "GroupMemberships",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupMemberships_UserId",
            table: "GroupMemberships",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Groups_AccountId",
            table: "Groups",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Groups_ContextType_ContextId",
            table: "Groups",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_Groups_GroupCategoryId",
            table: "Groups",
            column: "GroupCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Groups_RootAccountId",
            table: "Groups",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Groups_Uuid",
            table: "Groups",
            column: "Uuid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Groups_WikiId",
            table: "Groups",
            column: "WikiId",
            unique: true,
            filter: "[WikiId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_LatePolicies_CourseId",
            table: "LatePolicies",
            column: "CourseId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeGroups_ContextType_ContextId",
            table: "LearningOutcomeGroups",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeGroups_LearningOutcomeGroupId",
            table: "LearningOutcomeGroups",
            column: "LearningOutcomeGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeGroups_RootLearningOutcomeGroupId",
            table: "LearningOutcomeGroups",
            column: "RootLearningOutcomeGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeGroups_SourceOutcomeGroupId",
            table: "LearningOutcomeGroups",
            column: "SourceOutcomeGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeQuestionResults_LearningOutcomeId",
            table: "LearningOutcomeQuestionResults",
            column: "LearningOutcomeId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeQuestionResults_LearningOutcomeResultId",
            table: "LearningOutcomeQuestionResults",
            column: "LearningOutcomeResultId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeQuestionResults_RootAccountId",
            table: "LearningOutcomeQuestionResults",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeResults_ContentTagId",
            table: "LearningOutcomeResults",
            column: "ContentTagId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeResults_LearningOutcomeId_UserId",
            table: "LearningOutcomeResults",
            columns: new[] { "LearningOutcomeId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeResults_RootAccountId",
            table: "LearningOutcomeResults",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomeResults_UserId",
            table: "LearningOutcomeResults",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomes_ContextType_ContextId",
            table: "LearningOutcomes",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_LearningOutcomes_CopiedFromOutcomeId",
            table: "LearningOutcomes",
            column: "CopiedFromOutcomeId");

        migrationBuilder.CreateIndex(
            name: "IX_NotificationPolicies_CommunicationChannelId",
            table: "NotificationPolicies",
            column: "CommunicationChannelId");

        migrationBuilder.CreateIndex(
            name: "IX_NotificationPolicies_NotificationId_CommunicationChannelId",
            table: "NotificationPolicies",
            columns: new[] { "NotificationId", "CommunicationChannelId" });

        migrationBuilder.CreateIndex(
            name: "IX_PostPolicies_AssignmentId",
            table: "PostPolicies",
            column: "AssignmentId",
            unique: true,
            filter: "[AssignmentId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PostPolicies_CourseId_AssignmentId",
            table: "PostPolicies",
            columns: new[] { "CourseId", "AssignmentId" });

        migrationBuilder.CreateIndex(
            name: "IX_Pseudonyms_AccountId_UniqueId",
            table: "Pseudonyms",
            columns: new[] { "AccountId", "UniqueId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Pseudonyms_AuthenticationProviderId",
            table: "Pseudonyms",
            column: "AuthenticationProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_Pseudonyms_CommunicationChannelId",
            table: "Pseudonyms",
            column: "CommunicationChannelId");

        migrationBuilder.CreateIndex(
            name: "IX_Pseudonyms_SisCommunicationChannelId",
            table: "Pseudonyms",
            column: "SisCommunicationChannelId");

        migrationBuilder.CreateIndex(
            name: "IX_Pseudonyms_UserId",
            table: "Pseudonyms",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizGroups_AssessmentQuestionBankId",
            table: "QuizGroups",
            column: "AssessmentQuestionBankId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizGroups_QuizId",
            table: "QuizGroups",
            column: "QuizId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizGroups_RootAccountId",
            table: "QuizGroups",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizQuestions_AssessmentQuestionId",
            table: "QuizQuestions",
            column: "AssessmentQuestionId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizQuestions_QuizGroupId",
            table: "QuizQuestions",
            column: "QuizGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizQuestions_QuizId",
            table: "QuizQuestions",
            column: "QuizId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizQuestions_RootAccountId",
            table: "QuizQuestions",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizSubmissionEvents_QuizSubmissionId_Attempt",
            table: "QuizSubmissionEvents",
            columns: new[] { "QuizSubmissionId", "Attempt" });

        migrationBuilder.CreateIndex(
            name: "IX_QuizSubmissionEvents_RootAccountId",
            table: "QuizSubmissionEvents",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizSubmissions_QuizId_UserId",
            table: "QuizSubmissions",
            columns: new[] { "QuizId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_QuizSubmissions_RootAccountId",
            table: "QuizSubmissions",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizSubmissions_SubmissionId",
            table: "QuizSubmissions",
            column: "SubmissionId");

        migrationBuilder.CreateIndex(
            name: "IX_QuizSubmissions_UserId",
            table: "QuizSubmissions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Quizzes_AssignmentGroupId",
            table: "Quizzes",
            column: "AssignmentGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_Quizzes_AssignmentId",
            table: "Quizzes",
            column: "AssignmentId",
            unique: true,
            filter: "[AssignmentId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Quizzes_ContextType_ContextId",
            table: "Quizzes",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_Quizzes_RootAccountId",
            table: "Quizzes",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Roles_AccountId",
            table: "Roles",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Roles_RootAccountId",
            table: "Roles",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssessments_ArtifactType_ArtifactId",
            table: "RubricAssessments",
            columns: new[] { "ArtifactType", "ArtifactId" });

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssessments_AssessorId",
            table: "RubricAssessments",
            column: "AssessorId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssessments_RootAccountId",
            table: "RubricAssessments",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssessments_RubricAssociationId",
            table: "RubricAssessments",
            column: "RubricAssociationId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssessments_RubricId",
            table: "RubricAssessments",
            column: "RubricId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssessments_UserId",
            table: "RubricAssessments",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssociations_AssociationType_AssociationId",
            table: "RubricAssociations",
            columns: new[] { "AssociationType", "AssociationId" });

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssociations_ContextType_ContextId",
            table: "RubricAssociations",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssociations_RootAccountId",
            table: "RubricAssociations",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricAssociations_RubricId",
            table: "RubricAssociations",
            column: "RubricId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricCriteria_CreatedById",
            table: "RubricCriteria",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_RubricCriteria_DeletedById",
            table: "RubricCriteria",
            column: "DeletedById");

        migrationBuilder.CreateIndex(
            name: "IX_RubricCriteria_LearningOutcomeId",
            table: "RubricCriteria",
            column: "LearningOutcomeId");

        migrationBuilder.CreateIndex(
            name: "IX_RubricCriteria_RubricId_Order",
            table: "RubricCriteria",
            columns: new[] { "RubricId", "Order" });

        migrationBuilder.CreateIndex(
            name: "IX_Rubrics_ContextType_ContextId",
            table: "Rubrics",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_Rubrics_RootAccountId",
            table: "Rubrics",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Rubrics_RubricId",
            table: "Rubrics",
            column: "RubricId");

        migrationBuilder.CreateIndex(
            name: "IX_Rubrics_UserId",
            table: "Rubrics",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ScoreMetadata_ScoreId",
            table: "ScoreMetadata",
            column: "ScoreId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Scores_AssignmentGroupId",
            table: "Scores",
            column: "AssignmentGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_Scores_CustomGradeStatusId",
            table: "Scores",
            column: "CustomGradeStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_Scores_EnrollmentId_GradingPeriodId_AssignmentGroupId",
            table: "Scores",
            columns: new[] { "EnrollmentId", "GradingPeriodId", "AssignmentGroupId" });

        migrationBuilder.CreateIndex(
            name: "IX_Scores_GradingPeriodId",
            table: "Scores",
            column: "GradingPeriodId");

        migrationBuilder.CreateIndex(
            name: "IX_Scores_RootAccountId",
            table: "Scores",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_AssignmentId_UserId",
            table: "Submissions",
            columns: new[] { "AssignmentId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_AttachmentId",
            table: "Submissions",
            column: "AttachmentId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_CourseId",
            table: "Submissions",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_CustomGradeStatusId",
            table: "Submissions",
            column: "CustomGradeStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_GradingPeriodId",
            table: "Submissions",
            column: "GradingPeriodId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_GroupId",
            table: "Submissions",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_QuizSubmissionId",
            table: "Submissions",
            column: "QuizSubmissionId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_RootAccountId",
            table: "Submissions",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_UserId",
            table: "Submissions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Uuid",
            table: "Users",
            column: "Uuid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WikiPages_ContextType_ContextId",
            table: "WikiPages",
            columns: new[] { "ContextType", "ContextId" });

        migrationBuilder.CreateIndex(
            name: "IX_WikiPages_RootAccountId",
            table: "WikiPages",
            column: "RootAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_WikiPages_UserId",
            table: "WikiPages",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_WikiPages_WikiId_Url",
            table: "WikiPages",
            columns: new[] { "WikiId", "Url" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Wikis_RootAccountId",
            table: "Wikis",
            column: "RootAccountId");

        migrationBuilder.AddForeignKey(
            name: "FK_CommunicationChannels_Pseudonyms_PseudonymId",
            table: "CommunicationChannels",
            column: "PseudonymId",
            principalTable: "Pseudonyms",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Courses_EnrollmentTerms_EnrollmentTermId",
            table: "Courses",
            column: "EnrollmentTermId",
            principalTable: "EnrollmentTerms",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_QuizSubmissionEvents_QuizSubmissions_QuizSubmissionId",
            table: "QuizSubmissionEvents",
            column: "QuizSubmissionId",
            principalTable: "QuizSubmissions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_QuizSubmissions_Submissions_SubmissionId",
            table: "QuizSubmissions",
            column: "SubmissionId",
            principalTable: "Submissions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Accounts_GradingStandards_GradingStandardId",
            table: "Accounts");

        migrationBuilder.DropForeignKey(
            name: "FK_Assignments_GradingStandards_GradingStandardId",
            table: "Assignments");

        migrationBuilder.DropForeignKey(
            name: "FK_Courses_GradingStandards_GradingStandardId",
            table: "Courses");

        migrationBuilder.DropForeignKey(
            name: "FK_AssignmentGroups_Accounts_RootAccountId",
            table: "AssignmentGroups");

        migrationBuilder.DropForeignKey(
            name: "FK_Assignments_Accounts_RootAccountId",
            table: "Assignments");

        migrationBuilder.DropForeignKey(
            name: "FK_Attachments_Accounts_RootAccountId",
            table: "Attachments");

        migrationBuilder.DropForeignKey(
            name: "FK_AuthenticationProviders_Accounts_AccountId",
            table: "AuthenticationProviders");

        migrationBuilder.DropForeignKey(
            name: "FK_Courses_Accounts_AccountId",
            table: "Courses");

        migrationBuilder.DropForeignKey(
            name: "FK_Courses_Accounts_RootAccountId",
            table: "Courses");

        migrationBuilder.DropForeignKey(
            name: "FK_CustomGradeStatuses_Accounts_RootAccountId",
            table: "CustomGradeStatuses");

        migrationBuilder.DropForeignKey(
            name: "FK_EnrollmentTerms_Accounts_RootAccountId",
            table: "EnrollmentTerms");

        migrationBuilder.DropForeignKey(
            name: "FK_GradingPeriodGroups_Accounts_AccountId",
            table: "GradingPeriodGroups");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupCategories_Accounts_RootAccountId",
            table: "GroupCategories");

        migrationBuilder.DropForeignKey(
            name: "FK_Groups_Accounts_AccountId",
            table: "Groups");

        migrationBuilder.DropForeignKey(
            name: "FK_Groups_Accounts_RootAccountId",
            table: "Groups");

        migrationBuilder.DropForeignKey(
            name: "FK_Pseudonyms_Accounts_AccountId",
            table: "Pseudonyms");

        migrationBuilder.DropForeignKey(
            name: "FK_QuizSubmissions_Accounts_RootAccountId",
            table: "QuizSubmissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Quizzes_Accounts_RootAccountId",
            table: "Quizzes");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_Accounts_RootAccountId",
            table: "Submissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Wikis_Accounts_RootAccountId",
            table: "Wikis");

        migrationBuilder.DropForeignKey(
            name: "FK_Attachments_Users_UserId",
            table: "Attachments");

        migrationBuilder.DropForeignKey(
            name: "FK_CommunicationChannels_Users_UserId",
            table: "CommunicationChannels");

        migrationBuilder.DropForeignKey(
            name: "FK_CustomGradeStatuses_Users_CreatedById",
            table: "CustomGradeStatuses");

        migrationBuilder.DropForeignKey(
            name: "FK_CustomGradeStatuses_Users_DeletedById",
            table: "CustomGradeStatuses");

        migrationBuilder.DropForeignKey(
            name: "FK_Pseudonyms_Users_UserId",
            table: "Pseudonyms");

        migrationBuilder.DropForeignKey(
            name: "FK_QuizSubmissions_Users_UserId",
            table: "QuizSubmissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_Users_UserId",
            table: "Submissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Assignments_AssignmentGroups_AssignmentGroupId",
            table: "Assignments");

        migrationBuilder.DropForeignKey(
            name: "FK_Quizzes_AssignmentGroups_AssignmentGroupId",
            table: "Quizzes");

        migrationBuilder.DropForeignKey(
            name: "FK_Assignments_GroupCategories_GroupCategoryId",
            table: "Assignments");

        migrationBuilder.DropForeignKey(
            name: "FK_Groups_GroupCategories_GroupCategoryId",
            table: "Groups");

        migrationBuilder.DropForeignKey(
            name: "FK_Attachments_Folders_FolderId",
            table: "Attachments");

        migrationBuilder.DropForeignKey(
            name: "FK_CommunicationChannels_Pseudonyms_PseudonymId",
            table: "CommunicationChannels");

        migrationBuilder.DropForeignKey(
            name: "FK_Courses_EnrollmentTerms_EnrollmentTermId",
            table: "Courses");

        migrationBuilder.DropForeignKey(
            name: "FK_Courses_Wikis_WikiId",
            table: "Courses");

        migrationBuilder.DropForeignKey(
            name: "FK_Groups_Wikis_WikiId",
            table: "Groups");

        migrationBuilder.DropForeignKey(
            name: "FK_GradingPeriodGroups_Courses_CourseId",
            table: "GradingPeriodGroups");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_Courses_CourseId",
            table: "Submissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_Attachments_AttachmentId",
            table: "Submissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Quizzes_Assignments_AssignmentId",
            table: "Quizzes");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_Assignments_AssignmentId",
            table: "Submissions");

        migrationBuilder.DropForeignKey(
            name: "FK_GradingPeriods_GradingPeriodGroups_GradingPeriodGroupId",
            table: "GradingPeriods");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_Groups_GroupId",
            table: "Submissions");

        migrationBuilder.DropForeignKey(
            name: "FK_QuizSubmissions_Quizzes_QuizId",
            table: "QuizSubmissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Submissions_QuizSubmissions_QuizSubmissionId",
            table: "Submissions");

        migrationBuilder.DropTable(
            name: "AccountUsers");

        migrationBuilder.DropTable(
            name: "AssessmentQuestionBankUsers");

        migrationBuilder.DropTable(
            name: "ContextModuleProgressions");

        migrationBuilder.DropTable(
            name: "DiscussionEntries");

        migrationBuilder.DropTable(
            name: "GroupMemberships");

        migrationBuilder.DropTable(
            name: "LatePolicies");

        migrationBuilder.DropTable(
            name: "LearningOutcomeGroups");

        migrationBuilder.DropTable(
            name: "LearningOutcomeQuestionResults");

        migrationBuilder.DropTable(
            name: "NotificationPolicies");

        migrationBuilder.DropTable(
            name: "PostPolicies");

        migrationBuilder.DropTable(
            name: "QuizQuestions");

        migrationBuilder.DropTable(
            name: "QuizSubmissionEvents");

        migrationBuilder.DropTable(
            name: "RubricAssessments");

        migrationBuilder.DropTable(
            name: "RubricCriteria");

        migrationBuilder.DropTable(
            name: "ScoreMetadata");

        migrationBuilder.DropTable(
            name: "WikiPages");

        migrationBuilder.DropTable(
            name: "DiscussionTopics");

        migrationBuilder.DropTable(
            name: "LearningOutcomeResults");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "AssessmentQuestions");

        migrationBuilder.DropTable(
            name: "QuizGroups");

        migrationBuilder.DropTable(
            name: "RubricAssociations");

        migrationBuilder.DropTable(
            name: "Scores");

        migrationBuilder.DropTable(
            name: "ContentTags");

        migrationBuilder.DropTable(
            name: "AssessmentQuestionBanks");

        migrationBuilder.DropTable(
            name: "Rubrics");

        migrationBuilder.DropTable(
            name: "Enrollments");

        migrationBuilder.DropTable(
            name: "ContextModules");

        migrationBuilder.DropTable(
            name: "LearningOutcomes");

        migrationBuilder.DropTable(
            name: "CourseSections");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "GradingStandards");

        migrationBuilder.DropTable(
            name: "Accounts");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "AssignmentGroups");

        migrationBuilder.DropTable(
            name: "GroupCategories");

        migrationBuilder.DropTable(
            name: "Folders");

        migrationBuilder.DropTable(
            name: "Pseudonyms");

        migrationBuilder.DropTable(
            name: "AuthenticationProviders");

        migrationBuilder.DropTable(
            name: "CommunicationChannels");

        migrationBuilder.DropTable(
            name: "EnrollmentTerms");

        migrationBuilder.DropTable(
            name: "Wikis");

        migrationBuilder.DropTable(
            name: "Courses");

        migrationBuilder.DropTable(
            name: "Attachments");

        migrationBuilder.DropTable(
            name: "Assignments");

        migrationBuilder.DropTable(
            name: "GradingPeriodGroups");

        migrationBuilder.DropTable(
            name: "Groups");

        migrationBuilder.DropTable(
            name: "Quizzes");

        migrationBuilder.DropTable(
            name: "QuizSubmissions");

        migrationBuilder.DropTable(
            name: "Submissions");

        migrationBuilder.DropTable(
            name: "CustomGradeStatuses");

        migrationBuilder.DropTable(
            name: "GradingPeriods");
    }
}
