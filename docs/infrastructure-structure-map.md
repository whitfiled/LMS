# Infrastructure structure map

Status: SQL Server persistence foundation generated and applied locally. This document records the current Domain surface, explicit provider mappings, and verified local database state.

## Current boundary

The repository currently targets `net11.0`. SQL Server is the selected provider. `src/Infrastructure` contains a SQL Server-backed `LmsDbContext`, typed persistence options, an Infrastructure DI extension, and explicit configuration for the first core ownership slice. The context exposes only explicitly selected `DbSet<T>` members and performs no assembly scanning, so unmapped Domain types do not become tables accidentally. The development API reads the `Lms` connection string from configuration; production credentials remain external configuration concerns.

SQL Server naming, bigint, timestamp, JSON/text, array, decimal, identity, and migration conventions are recorded in the explicit configuration classes. Application ports, authentication, authorization, and API behavior remain separate concerns.

### Local database verification

Migration `20261130125424_InitialSqlServer` is applied to the local `LmsLocalDB` instance and creates 52 application tables. `LmsSqlServerIntegrationTests` verifies the applied migration and table count against SQL Server. The test uses `LMS_SQLSERVER_CONNECTION` when provided and otherwise targets the development `LmsLocalDB` instance.

### Implemented SQL Server mapping slice

The current Infrastructure code explicitly maps `Account`, `AccountUser`, `Course`, `CourseSection`, `Enrollment` and its existing subclasses, `EnrollmentTerm`, `Role`, `User`, `AuthenticationProvider`, `Pseudonym`, `CommunicationChannel`, `Notification`, `NotificationPolicy`, `AssignmentGroup`, the `AbstractAssignment`/`Assignment` hierarchy, `Folder`, `Attachment`, `Group`, `GroupCategory`, `GroupMembership`, `GradingStandard`, `PostPolicy`, `LatePolicy`, `GradingPeriodGroup`, `GradingPeriod`, `Score`, `ScoreMetadata`, `Submission`, `CustomGradeStatus`, `Quiz`, `QuizGroup`, `QuizQuestion`, `QuizSubmission`, `QuizSubmissionEvent`, `AssessmentQuestionBank`, `AssessmentQuestion`, `AssessmentQuestionBankUser`, `Rubric`, `RubricAssociation`, `RubricAssessment`, `RubricCriterion`, `ContentTag`, `LearningOutcome`, `LearningOutcomeGroup`, `LearningOutcomeResult`, `LearningOutcomeQuestionResult`, `DiscussionTopic`, `Announcement`, `DiscussionEntry`, `Wiki`, `WikiPage`, `ContextModule`, and `ContextModuleProgression`. It configures their declared scalar properties, enum conversions, core foreign keys, distinct pseudonym/channel relationships, assignment ownership, folder hierarchy, attachment self-references, group/category ownership, membership uniqueness, grading-policy precision/defaults, grading-period ownership, score relationships, JSON calculation details, submission ownership, custom-status creator/deleter links, quiz/question/event relationships, separate quiz-submission references, question-bank ownership, quiz-question links, rubric ownership, polymorphic association/artifact IDs, persisted criteria, outcome/content-tag alignments, outcome self/copy relationships, SQL Server JSON storage for nullable root-account ID arrays, discussion topic/entry ownership, announcement inheritance, reply self-references, Wiki Course/Group ownership through `Course.WikiId` and `Group.WikiId`, WikiPage ownership, module ownership/progression, and restrictive delete behavior in the organized `Persistence/Configuration` classes. Polymorphic grading-standard and outcome context ownership remain scalar and explicitly deferred. Module requirement, prerequisite, item, and evidence payloads remain non-entity values. `LmsDbContextFactory` now provides migration design-time creation using `LMS_SQLSERVER_CONNECTION` or a local SQL Server default. The initial SQL Server migration `InitialSqlServer` has been generated and is pending database review/application.

## Inventory and proposed storage classification

The source inventory contains 120 current Domain declarations (75 classes/records and 45 enums, including behavior/result declarations). The tables below name every declaration and give its current storage status. The declaration count is from the current `src/Domain` source, including nested records and static behavior classes.

`Entity` means a candidate persisted row after explicit configuration. `Payload/value` means it is currently serialized or embedded data and must not be discovered as a table. `Helper/result` means executable domain behavior or an application-facing value and is not persisted. `Enum` is stored only as part of an owning entity when that entity is mapped.

| Folder | Entity candidates | Payload/value or helper | Enums |
|---|---|---|---|
| Accounts | `Account`, `AccountUser` | — | `AccountState`, `AccountUserState` |
| Assessments | `AssessmentQuestion`, `AssessmentQuestionBank`, `AssessmentQuestionBankUser` | — | `AssessmentQuestionBankWorkflowState`, `AssessmentQuestionWorkflowState` |
| Assignments | `AbstractAssignment`, `Assignment`, `AssignmentGroup` | — | `AssignmentGroupWorkflowState`, `AssignmentWorkflowState` |
| Authentication | `AuthenticationProvider`, `Pseudonym` | — | `AuthenticationProviderState`, `PseudonymState` |
| Communication | `CommunicationChannel` | — | `CommunicationChannelState`, `CommunicationChannelType` |
| Content | `ContentTag` | — | `ContentTagWorkflowState` |
| Courses | `Course`, `CourseSection` | — | `CourseSectionState`, `CourseState` |
| Discussions | `Announcement`, `DiscussionEntry`, `DiscussionTopic` | — | `DiscussionEntryWorkflowState`, `DiscussionTopicWorkflowState` |
| Enrollments | `Enrollment`, `DesignerEnrollment`, `ObserverEnrollment`, `StudentEnrollment`, `StudentViewEnrollment`, `TaEnrollment`, `TeacherEnrollment` | — | `EnrollmentWorkflowState` |
| Files | `Attachment`, `Folder` | — | `AttachmentWorkflowState`, `FolderWorkflowState` |
| Grading | `CustomGradeStatus`, `GradingPeriod`, `GradingPeriodGroup`, `GradingStandard`, `LatePolicy`, `PostPolicy`, `Score`, `ScoreMetadata` | `GradeVisibility`, `GradingValidation`, `SubmissionGradingService` | `CustomGradeStatusWorkflowState`, `GradingPeriodGroupWorkflowState`, `GradingPeriodWorkflowState`, `GradingStandardWorkflowState`, `ScoreMetadataWorkflowState`, `ScoreWorkflowState` |
| Groups | `Group`, `GroupCategory`, `GroupMembership` | — | `GroupMembershipWorkflowState`, `GroupWorkflowState` |
| Modules | `ContextModule`, `ContextModuleProgression` | `ModuleCompletionRequirement`, `ModuleIncompleteRequirement`, `ModuleItem`, `ModulePrerequisite`, `ModuleBehavior`, `ModuleEvidence` and its evidence/result records | `ContextModuleProgressionWorkflowState`, `ContextModuleWorkflowState` |
| Notifications | `Notification`, `NotificationPolicy` | — | `NotificationFrequency` |
| Outcomes | `LearningOutcome`, `LearningOutcomeGroup`, `LearningOutcomeResult`, `LearningOutcomeQuestionResult` | — | `LearningOutcomeGroupWorkflowState`, `LearningOutcomeResultWorkflowState`, `LearningOutcomeWorkflowState` |
| Pages | `Wiki`, `WikiPage` | — | `WikiPageWorkflowState` |
| Quizzes | `Quiz`, `QuizGroup`, `QuizQuestion`, `QuizSubmission`, `QuizSubmissionEvent` | — | `QuizQuestionWorkflowState`, `QuizSubmissionWorkflowState`, `QuizWorkflowState` |
| Roles | `Role` | — | `RoleBaseType`, `RoleState` |
| Rubrics | `Rubric`, `RubricAssessment`, `RubricAssociation`, `RubricCriterion` | — | `RubricAssociationWorkflowState`, `RubricCriterionWorkflowState`, `RubricWorkflowState` |
| Submissions | `Submission` | — | `SubmissionWorkflowState` |
| Terms | `EnrollmentTerm` | — | `EnrollmentTermState` |
| Users | `User` | — | `UserState` |
| Validation | — | `DomainActor`, `DomainValidationResult` | `DomainCapability` |

The table is an inventory, not an authorization to map every class. In particular, module requirement/evidence records, rubric serialized criteria, validation results, grade-visibility projections, and grading/module behavior are not tables in this batch. `Announcement` and enrollment subclasses inherit from persisted base types and require an explicit inheritance decision.

## Per-type audit ledger

This ledger is the type-by-type mapping checklist generated from the current C# declarations. `?` means the Domain property is nullable; `text` means an opaque string payload; `poly` means an ID/type pair with no relational FK. Property names, types, nullable FKs, and navigation names below are Domain facts. Indexes, uniqueness, delete behavior, and provider mappings are `undecided` unless explicitly marked otherwise. Canvas rules are recorded separately and never used to invent a Domain property. Canvas comparisons use the corresponding model under commit [`1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`](https://github.com/instructure/canvas-lms/tree/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c) and the consolidated schema migration [`20101210192618_init_canvas_db.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/db/migrate/20101210192618_init_canvas_db.rb). Where Canvas has no separate table for a helper/value, that is stated explicitly.

### Persisted entity declarations

| Type | Key; foreign keys/navigation nullability | Fields, defaults, constraints, and indexes to configure | Canvas source / status |
|---|---|---|---|
| `Account` | `Id`; `ParentAccountId?`/`ParentAccount?`, `RootAccountId?`/`RootAccount?`, `GradingStandardId?`/`GradingStandard?` | `Name`, `Uuid`; nullable SIS/locale/time-zone fields; `AccountState`/timestamps; hierarchy and uniqueness undecided | `app/models/account.rb`; entity candidate |
| `AccountUser` | `Id`; required Account/User/Role, optional inviter | workflow state and timestamps; account-user uniqueness | `app/models/account_user.rb`; entity candidate |
| `AssessmentQuestion` | `Id`; `AssessmentQuestionBankId?`, `RootAccountId?`; QuizQuestion owns the stored `AssessmentQuestionId` reference | nullable name/data/position/migration/deletion metadata; active/independently-edited/deleted | `app/models/assessment_question.rb`; entity candidate |
| `AssessmentQuestionBank` | `Id`; `ContextId?`/`ContextType?` poly, `RootAccountId?` | nullable title/data/migration/deleted metadata; active/deleted; context/type index | `app/models/assessment_question_bank.rb`; entity candidate |
| `AssessmentQuestionBankUser` | `Id`; required bank/user | required timestamps; bookmark/read-access link; no invented composite unique constraint | `app/models/assessment_question_bank_user.rb`; entity candidate |
| `AbstractAssignment` | inherited `Id`; Course/AssignmentGroup/GradingStandard links are optional where declared | assignment dates, points, submission settings, workflow/posting metadata; inheritance mapping required | `app/models/abstract_assignment.rb`; inheritance decision |
| `Assignment` | inherits every property/navigation declared by `AbstractAssignment`; `Assignment.cs` declares no additional persisted properties | effective key/FKs/scalars are the AbstractAssignment row above; inheritance strategy undecided | `app/models/assignment.rb`; inheritance candidate |
| `AssignmentGroup` | `Id`; required Course, optional rules/policy links | name/position/group weight and workflow metadata; course-position index | `app/models/assignment_group.rb`; entity candidate |
| `AuthenticationProvider` | `Id`; optional account/root-account context | provider type/fields/status; account/provider uniqueness decision | `app/models/authentication_provider.rb`; entity candidate |
| `Pseudonym` | `Id`; required User, optional Account/AuthenticationProvider | unique login/issuer fields, workflow state, timestamps; user-login indexes | `app/models/pseudonym.rb`; entity candidate |
| `CommunicationChannel` | `Id`; required User, optional Pseudonym | path/type/position/workflow/timestamps; user/path indexes | `app/models/communication_channel.rb`; entity candidate |
| `ContentTag` | `Id`; `ContextId`/`ContextType` poly; optional Content, Outcome, RubricAssociation, Module, AssociatedAsset | nullable title/tag/url/comments/migration; nullable mastery; workflow/timestamps; poly indexes | `app/models/content_tag.rb`; entity candidate |
| `Course` | `Id`; required Account/RootAccount/EnrollmentTerm, optional Wiki/GradingStandard | required name/code/uuid; `GradingStandardId = 0` sentinel; state/timestamps; ownership indexes | `app/models/course.rb`; entity candidate |
| `CourseSection` | `Id`; required Course/RootAccount, optional EnrollmentTerm/NonxlistCourse | required name; section dates/default flag/state; course index | `app/models/course_section.rb`; entity candidate |
| `DiscussionTopic` | `Id`; poly context; optional User/Editor/Assignment/Attachment/RootTopic/GroupCategory | nullable content/dates; boolean discussion flags; workflow/deletion; context and root indexes | `app/models/discussion_topic.rb`; entity candidate |
| `Announcement` | inherits every property/navigation declared by `DiscussionTopic`; `Announcement.cs` declares no additional persisted properties | effective key/FKs/scalars are the DiscussionTopic row above; inheritance strategy undecided | `app/models/announcement.rb`; inheritance candidate |
| `DiscussionEntry` | `Id`; required Topic/RootAccount, optional User/Editor/Attachment/Parent/Root/Quoted/PinnedBy | nullable message/migration/pin/LTI/depth/rating; reply self-FKs and deletion state | `app/models/discussion_entry.rb`; entity candidate |
| `Enrollment` | `Id`; required User/Course/Section/RootAccount/Role, optional SIS pseudonym/associated user | workflow and nullable dates; role/course/user/section indexes; subclass discriminator decision | `app/models/enrollment.rb`; inheritance candidate |
| `DesignerEnrollment` | inherits every property/navigation declared by `Enrollment`; no additional properties | effective key/FKs/scalars are the Enrollment row above; discriminator/role mapping undecided | `app/models/enrollments/designer_enrollment.rb`; inheritance candidate |
| `ObserverEnrollment` | inherits every property/navigation declared by `Enrollment`; no additional properties | effective key/FKs/scalars are the Enrollment row above; discriminator/role mapping undecided | `app/models/enrollments/observer_enrollment.rb`; inheritance candidate |
| `StudentEnrollment` | inherits every property/navigation declared by `Enrollment`; no additional properties | effective key/FKs/scalars are the Enrollment row above; discriminator/role mapping undecided | `app/models/enrollments/student_enrollment.rb`; inheritance candidate |
| `StudentViewEnrollment` | inherits every property/navigation declared by `StudentEnrollment` and therefore `Enrollment`; no additional properties | effective key/FKs/scalars are the Enrollment row above; discriminator mapping undecided | `app/models/enrollments/student_view_enrollment.rb`; inheritance candidate |
| `TaEnrollment` | inherits every property/navigation declared by `Enrollment`; no additional properties | effective key/FKs/scalars are the Enrollment row above; discriminator/role mapping undecided | `app/models/enrollments/ta_enrollment.rb`; inheritance candidate |
| `TeacherEnrollment` | inherits every property/navigation declared by `Enrollment`; no additional properties | effective key/FKs/scalars are the Enrollment row above; discriminator/role mapping undecided | `app/models/enrollments/teacher_enrollment.rb`; inheritance candidate |
| `Attachment` | `Id`; `ContextId`/`ContextType` required poly, `RootAccountId?`, `UserId?`, `FolderId?`, root/replacement attachment IDs optional | nullable filename/content type/size/namespace/deletion metadata; defaults for category/visibility/file state; folder/context indexes undecided | `app/models/attachment.rb`; entity candidate |
| `Folder` | `Id`; required context/root metadata, optional Parent/ParentRoot | required `RootAccountId`; nullable timestamps/deletion; self-parent indexes; no global soft-delete | `app/models/folder.rb`; entity candidate |
| `CustomGradeStatus` | `Id`; required `RootAccountId`/`CreatedById`, optional `DeletedById` | required `Name`/`Color`, nullable `Icon`; boolean defaults for submission/final-grade applicability; workflow/timestamps; root-account/name uniqueness undecided | `app/models/custom_grade_status.rb`; entity candidate |
| `GradingPeriodGroup` | `Id`; `AccountId?` (RootAccount navigation), `CourseId?`, denormalized `RootAccountId?` | nullable title/weighted; display default false; active/deleted; Canvas ownership rule and any database uniqueness are not implemented/undecided | `app/models/grading_period_group.rb`; entity candidate |
| `GradingPeriod` | `Id`; required Group; no Course/Account/Term FK | nullable title/close/weight/root account; required dates; active/deleted; group index | `app/models/grading_period.rb`; entity candidate |
| `GradingStandard` | `Id`; required ContextId/ContextType poly; optional User/RootAccount | nullable title/data/code/migration; points-based false, scaling 1; active/deleted/archived; context index | `app/models/grading_standard.rb`; entity candidate |
| `PostPolicy` | `Id`; `CourseId?`, `AssignmentId?`, `RootAccountId?` | post-manually false; unique `(CourseId, AssignmentId)` with null-default caveat | `app/models/post_policy.rb`; entity candidate |
| `LatePolicy` | `Id`; required Course, optional RootAccount | deduction defaults and interval `day`/`hour`; unique CourseId; no workflow state | `app/models/late_policy.rb`; entity candidate |
| `Score` | `Id`; `EnrollmentId`/`Enrollment` required; `GradingPeriodId?`/`GradingPeriod?`, `AssignmentGroupId?`/`AssignmentGroup?`, `RootAccountId?`/`RootAccount?`, `CustomGradeStatusId?`/`CustomGradeStatus?` | `CourseScore:bool=false`; nullable `CurrentScore`, `FinalScore`, `UnpostedCurrentScore`, `UnpostedFinalScore`, `CurrentPoints`, `UnpostedCurrentPoints`, `FinalPoints`, `UnpostedFinalPoints`, `OverrideScore`; nullable `CreatedAt`/`UpdatedAt`; `ScoreMetadata?`; no `AssignmentId`; indexes/uniqueness undecided | Canvas score source; entity candidate |
| `ScoreMetadata` | `Id`; required `ScoreId`/`Score` | `CalculationDetails:JsonObject` initialized to an empty object; workflow/timestamps; one-to-one/uniqueness for ScoreId undecided | Canvas score metadata source; entity candidate |
| `Group` | `Id`; required context/course/account links as declared | nullable name/default view (`feed`); workflow/timestamps; context indexes | `app/models/group.rb`; entity candidate |
| `GroupCategory` | `Id`; required Account/Course context as declared | name/self-signup/limits/workflow; context index | `app/models/group_category.rb`; entity candidate |
| `GroupMembership` | `Id`; required Group/User, optional GroupCategory | workflow/timestamps; unique group-user membership | `app/models/group_membership.rb`; entity candidate |
| `ContextModule` | `Id`; poly context/course ownership | nullable name/description/payload/position; workflow/timestamps; context-position index | `app/models/context_module.rb`; entity candidate |
| `ContextModuleProgression` | `Id`; required Module/User, optional completion metadata | workflow and timestamps; module-user uniqueness | `app/models/context_module_progression.rb`; entity candidate |
| `Notification` | `Id`; `NotificationPolicies` collection; no recipient/context FK properties | required `Name`, `Category`, `Subject` with `No Subject` default; timestamps; template identity/category indexes undecided | `app/models/notification.rb`; entity candidate |
| `NotificationPolicy` | `Id`; required `NotificationId`/`Notification` and `CommunicationChannelId`/`CommunicationChannel` | required nonnullable `Frequency`; timestamps; notification/channel uniqueness/indexes undecided | `app/models/notification_policy.rb`; entity candidate |
| `LearningOutcome` | `Id`; optional Account/Course, copied/source self-links | nullable data, calculation metadata, archived timestamp, root-account ID array; active queries exclude archived/deleted but retain retired | `app/models/learning_outcome.rb`; entity candidate |
| `LearningOutcomeGroup` | `Id`; optional Account/Course/RootAccount, parent/source/root self-links | required Title; nullable archived timestamp; active/deleted/archived; parent/root/source indexes | `app/models/learning_outcome_group.rb`; entity candidate |
| `LearningOutcomeResult` | `Id`; Outcome/User/ContentTag relationships as declared | nullable score/result data; workflow/timestamps; outcome-user indexes | `app/models/learning_outcome_result.rb`; entity candidate |
| `LearningOutcomeQuestionResult` | `Id`; result/question links as declared | nullable question/result values; result index | Canvas outcome question-result source; entity candidate |
| `Wiki` | `Id`; Course? or Group? owner; `RootAccountId` is tenancy metadata | owner references are stored on Course and Group; Wiki is not Account-owned; owner uniqueness/indexes | `app/models/wiki.rb`; entity candidate |
| `WikiPage` | `Id`; required Wiki/RootAccount/context, optional User | required title/url; nullable body/editing roles; workflow/revision/publish timestamps | `app/models/wiki_page.rb`; entity candidate |
| `Quiz` | `Id`; required Course, optional Assignment/RootAccount | quiz settings/data/workflow/timestamps; course index | `app/models/quizzes/quiz.rb`; entity candidate |
| `QuizGroup` | `Id`; required Quiz, optional Assignment/QuestionBank | position/points/question count; quiz index | `app/models/quizzes/quiz_group.rb`; entity candidate |
| `QuizQuestion` | `Id`; required Quiz, optional AssessmentQuestion | nullable question payload/position; workflow; quiz-position index | `app/models/quizzes/quiz_question.rb`; entity candidate |
| `QuizSubmission` | `Id`; required Quiz; optional User/Submission/RootAccount | current record uniqueness `(QuizId, UserId)`; nullable attempt/score/payload; workflow/timestamps | `app/models/quizzes/quiz_submission.rb`; entity candidate |
| `QuizSubmissionEvent` | `Id`; required QuizSubmission/Attempt/EventType; optional RootAccount | nullable JSON text/event timestamp; created timestamp; submission-attempt index | `app/models/quizzes/quiz_submission_event.rb`; entity candidate |
| `Role` | `Id`; account/root ownership as declared | name/base type/status; account-role uniqueness | `app/models/role.rb`; entity candidate |
| `Rubric` | `Id`; optional Context/User/SourceRubric/RootAccount | nullable data/summary/context code/migration; defaults and workflow; context/source indexes | `app/models/rubric.rb`; entity candidate |
| `RubricAssessment` | `Id`; required `RubricId`/`Rubric`, optional `RubricAssociationId`/`RubricAssociation`, `UserId?`/`User?`, `AssessorId?`/`Assessor?`, `RootAccountId?`/`RootAccount?`; required artifact `ArtifactId`/`ArtifactType` poly | optional attempt/score/data; `HidePoints=false`; required assessment type; Canvas artifact/assessor validation is not implemented here; indexes undecided | `app/models/rubric_assessment.rb`; entity candidate |
| `RubricAssociation` | `Id`; required Rubric; separate owning Context poly and target Association poly | nullable grading/visibility flags/url; active/deleted; context-target indexes | `app/models/rubric_association.rb`; entity candidate |
| `RubricCriterion` | `Id`; required Rubric/RootAccount/CreatedBy, optional Outcome/DeletedBy | required order/decimal points; nullable mastery/descriptions; booleans false; active/deleted | `app/models/rubric_criterion.rb`; entity candidate |
| `Submission` | `Id`; required Assignment/User/Course as declared; optional GradingPeriod/QuizSubmission | assignment-student lookup index `(AssignmentId, UserId)`; nullable grade/score/feedback; workflow/deletion | `app/models/submission.rb`; entity candidate |
| `EnrollmentTerm` | `Id`; account/root ownership | required name; nullable dates/state; account index | `app/models/enrollment_term.rb`; entity candidate |
| `User` | `Id`; no direct Account/RootAccount FK; `Pseudonyms`, `AccountUsers`, `Enrollments`, `CommunicationChannels`, `ContextModuleProgressions`, `Submissions`, `GroupMemberships`, `AssessmentQuestionBankUsers`, `QuizSubmissions` collections | required `Uuid`/`Name`; nullable `ShortName`, `SortableName`, `Locale`, `TimeZone`, `Pronouns`; workflow/timestamps; identity indexes undecided | `app/models/user.rb`; entity candidate |

### Non-entity declarations and enum storage

| Type | Classification and persistence rule | Source/status |
|---|---|---|
| `AccountState` | enum; stored on Account with explicit conversion | `app/models/account.rb`; no table |
| `AccountUserState` | enum; stored on AccountUser | `app/models/account_user.rb`; no table |
| `AssessmentQuestionBankWorkflowState` | enum; stored on AssessmentQuestionBank | `app/models/assessment_question_bank.rb`; no table |
| `AssessmentQuestionWorkflowState` | enum; stored on AssessmentQuestion | `app/models/assessment_question.rb`; no table |
| `AssignmentGroupWorkflowState` | enum; stored on AssignmentGroup | `app/models/assignment_group.rb`; no table |
| `AssignmentWorkflowState` | enum; stored on Assignment | `app/models/assignment.rb`; no table |
| `AuthenticationProviderState` | enum; stored on AuthenticationProvider | `app/models/authentication_provider.rb`; no table |
| `PseudonymState` | enum; stored on Pseudonym | `app/models/pseudonym.rb`; no table |
| `CommunicationChannelState` | enum; stored on CommunicationChannel | `app/models/communication_channel.rb`; no table |
| `CommunicationChannelType` | enum; stored on CommunicationChannel | `app/models/communication_channel.rb`; no table |
| `ContentTagWorkflowState` | enum; stored on ContentTag | `app/models/content_tag.rb`; no table |
| `CourseSectionState` | enum; stored on CourseSection | `app/models/course_section.rb`; no table |
| `CourseState` | enum; stored on Course | `app/models/course.rb`; no table |
| `DiscussionEntryWorkflowState` | enum; stored on DiscussionEntry | `app/models/discussion_entry.rb`; no table |
| `DiscussionTopicWorkflowState` | enum; stored on DiscussionTopic | `app/models/discussion_topic.rb`; no table |
| `EnrollmentWorkflowState` | enum; stored on Enrollment hierarchy | `app/models/enrollment.rb`; no table |
| `AttachmentWorkflowState` | enum; stored on Attachment | `app/models/attachment.rb`; no table |
| `FolderWorkflowState` | enum; stored on Folder | `app/models/folder.rb`; no table |
| `CustomGradeStatusWorkflowState` | enum; stored on CustomGradeStatus | `app/models/custom_grade_status.rb`; no table |
| `GradingPeriodGroupWorkflowState` | enum; stored on GradingPeriodGroup | `app/models/grading_period_group.rb`; no table |
| `GradingPeriodWorkflowState` | enum; stored on GradingPeriod | `app/models/grading_period.rb`; no table |
| `GradingStandardWorkflowState` | enum; stored on GradingStandard | `app/models/grading_standard.rb`; no table |
| `ScoreMetadataWorkflowState` | enum; stored on ScoreMetadata | score metadata source; no table |
| `ScoreWorkflowState` | enum; stored on Score | `app/models/score.rb`; no table |
| `GroupMembershipWorkflowState` | enum; stored on GroupMembership | `app/models/group_membership.rb`; no table |
| `GroupWorkflowState` | enum; stored on Group | `app/models/group.rb`; no table |
| `ContextModuleProgressionWorkflowState` | enum; stored on ContextModuleProgression | `app/models/context_module_progression.rb`; no table |
| `ContextModuleWorkflowState` | enum; stored on ContextModule | `app/models/context_module.rb`; no table |
| `NotificationFrequency` | enum/value; stored on notification policy fields | notification source; no table |
| `LearningOutcomeGroupWorkflowState` | enum; stored on LearningOutcomeGroup | `app/models/learning_outcome_group.rb`; no table |
| `LearningOutcomeResultWorkflowState` | enum; stored on LearningOutcomeResult | `app/models/learning_outcome_result.rb`; no table |
| `LearningOutcomeWorkflowState` | enum; stored on LearningOutcome | `app/models/learning_outcome.rb`; no table |
| `WikiPageWorkflowState` | enum; stored on WikiPage | `app/models/wiki_page.rb`; no table |
| `QuizQuestionWorkflowState` | enum; stored on QuizQuestion | `app/models/quizzes/quiz_question.rb`; no table |
| `QuizSubmissionWorkflowState` | enum; stored on QuizSubmission | `app/models/quizzes/quiz_submission.rb`; no table |
| `QuizWorkflowState` | enum; stored on Quiz | `app/models/quizzes/quiz.rb`; no table |
| `RoleBaseType` | enum; stored on Role | `app/models/role.rb`; no table |
| `RoleState` | enum; stored on Role | `app/models/role.rb`; no table |
| `RubricAssociationWorkflowState` | enum; stored on RubricAssociation | `app/models/rubric_association.rb`; no table |
| `RubricCriterionWorkflowState` | enum; stored on RubricCriterion | `app/models/rubric_criterion.rb`; no table |
| `RubricWorkflowState` | enum; stored on Rubric | `app/models/rubric.rb`; no table |
| `SubmissionWorkflowState` | enum; stored on Submission | `app/models/submission.rb`; no table |
| `EnrollmentTermState` | enum; stored on EnrollmentTerm | `app/models/enrollment_term.rb`; no table |
| `UserState` | enum; stored on User | `app/models/user.rb`; no table |
| `DomainCapability` | enum; authorization capability value, never persisted | `src/Domain/Validation/DomainActor.cs`; helper |
| `ModuleCompletionRequirement` | owned SQL row keyed by `(ContextModuleId, Id)`; `Id` is supplied as the module item ID, not generated | type plus nullable score/percentage; owned mapping differs from Canvas serialized metadata | `src/Domain/Modules/ModuleCompletionRequirement.cs`; helper payload |
| `ModuleIncompleteRequirement` | value/payload declaration; `Id` identifies a ModuleItem in the MVP evaluator | type plus nullable score/percentage/current score; serialized module metadata; deferred mapping | `src/Domain/Modules/ModuleIncompleteRequirement.cs`; helper payload |
| `ModuleItem` | SQL row with generated `Id` and `ContextModuleId` owner link; `ContentId?`/`ContentType` remain payload references | nullable title/position/completion flag; MVP-specific table, not a Canvas table mapping | `src/Domain/Modules/ModuleItem.cs`; helper/value |
| `ModulePrerequisite` | value/payload declaration; `PrerequisiteModuleId` identifies another module | type/name; no join table in MVP | `src/Domain/Modules/ModulePrerequisite.cs`; helper payload |
| `ModuleBehavior` | static domain behavior; not persisted | module validation/publication/progression logic | `src/Domain/Modules/ModuleBehavior.cs`; helper |
| `ModuleItemEvidence` | record input to module evaluation; `ItemId` identifies a module item | completed plus nullable score/percentage; not persisted | `src/Domain/Modules/ModuleEvidence.cs`; helper |
| `ModulePrerequisiteEvidence` | record input to module evaluation; `PrerequisiteModuleId` identifies a prerequisite module | completed flag; not persisted | `src/Domain/Modules/ModuleEvidence.cs`; helper |
| `ModuleEvaluationResult` | record output from module evaluation | unlock/completion flags, locked/accessible item IDs, errors; not persisted | `src/Domain/Modules/ModuleEvidence.cs`; helper |
| `DomainActor` | readonly record struct carrying capabilities; not persisted | `src/Domain/Validation/DomainActor.cs`; helper |
| `DomainValidationResult` | validation result; not persisted | `src/Domain/Validation/DomainValidationResult.cs`; helper |
| `GradeVisibilityResult` | projection record containing only permitted grade/score/feedback/publication state; not persisted | `src/Domain/Grading/GradeVisibility.cs`; helper |
| `ScoreVisibilityResult` | projection record for score visibility; not persisted | `src/Domain/Grading/GradeVisibility.cs`; helper |
| `GradeVisibility` | static policy; not persisted | `src/Domain/Grading/GradeVisibility.cs`; helper |
| `GradingValidation` | static validation behavior; not persisted | `src/Domain/Grading/GradingValidation.cs`; helper |
| `SubmissionGradingService` | static submission/grading behavior; not persisted | `src/Domain/Grading/SubmissionGradingService.cs`; helper |

The two module evidence records are nested declarations rather than separate source files; they are listed individually by role above. `DomainCapability` is deliberately listed as an enum, not a class. The visibility records are projections and must never be included in an EF model.

## Implemented Domain behavior versus audit claims

Only the following behavior claims are marked implemented because the corresponding methods exist in the current C# source:

| Implementation | Verified source | Behavior recorded here |
|---|---|---|
| Assignment validation | `AbstractAssignment.Validate` → `GradingValidation.ValidateAssignment` | Course context/type, title, grading type, finite/nonnegative points, allowed-attempt sentinel, and unlock/due/lock ordering checks. |
| Submission ownership validation | `GradingValidation.ValidateSubmissionOwnership` | Positive user/course checks, course identity consistency, persisted assignment-ID matching, and transient assignment-reference matching. |
| Course validation | `Course.Validate` → `GradingValidation.ValidateCourse` | Required account/term/name/code/UUID, nonnegative root-account ID, date ordering, and loaded account/root/term consistency when those navigations are present. |
| Course/assignment publication | `Course.TryPublish`, `AbstractAssignment.TryPublish` | Validation occurs before the workflow mutation; rejected validation leaves the entity unchanged. |
| Enrollment activation | `Enrollment.Validate`, `Enrollment.TryActivate` | Only the checks implemented in those methods are claimed; persistence constraints and authorization remain outside Domain. |
| Submission/grading | `SubmissionGradingService` | Submission, grade, and post operations use the existing capability and validation methods; persistence/history is not implied. |
| Grade projections | `GradeVisibility.GetStudentView` and `GetScoreView` | Capability-gated published/unpublished projections; projection records are not persisted entities. |
| Module behavior | `ModuleBehavior.Validate`, `TryPublish`, `Evaluate` | Only the implemented module validation/publication/evaluation behavior is claimed; broader Canvas rules remain deferred. |

Canvas validations, model callbacks, indexes, unique constraints, filtered queries, and database cascades not listed in this table are source/audit findings or proposed persistence decisions, not implemented Domain behavior. This distinction prevents a schema document from claiming a rule merely because Canvas has it.

## Identity, fields, and lifecycle conventions

* Candidate entities use `long Id { get; private set; }` or source-backed foreign keys. The identity strategy is undecided: use database-generated `bigint` only after the selected provider and migration strategy are recorded. Module item IDs are currently in-memory domain identities and are not evidence of a table key.
* `DateTimeOffset` is the Domain timestamp convention, including nullable timestamps where Canvas permits null. The database precision, UTC enforcement, and generated-versus-application timestamps are not yet configured. Existing explicit-clock behavior remains in Domain/Application.
* Nullable C# fields remain nullable even where Canvas model validation requires presence. Initializers are metadata defaults, not validation. Examples include course/assignment titles, `LearningOutcomeGroup.Title`, rubric payloads, and policy settings.
* Workflow enums are not independent tables. They need explicit integer or string conversion after the provider/schema decision. Workflow values and `DeletedAt` are separate; no global soft-delete filter or cascade policy is assumed.
* Decimal and floating-point fields require source-backed precision decisions. Grading-standard and policy decimals, rubric scores, points, and percentages must not be silently converted to provider defaults.
* Nullable serialized strings remain opaque text for now. This includes rubric `Data`/`SummaryData`, outcome `Data`, assessment question/quiz/submission payloads, module completion events and requirement payloads, discussion/notification payloads, and other source JSON coder fields. They are not native JSON columns in this audit.

## Relationship and key ledger

| Area | Storage decision required later |
|---|---|
| Courses/accounts/sections/terms | Configure required ownership FKs and loaded-navigation consistency validated by Domain. Course grading-standard `0` remains Canvas’s built-in sentinel and is distinct from null. |
| Enrollments | The C# enrollment hierarchy needs a discriminator/single-table or separate-table decision. Required User, Course, Section, RootAccount, and Role links must be explicit. |
| Assignments/submissions/scores | Keep assignment inheritance, submission records, posted/unposted values, and Score rows distinct. Do not collapse grading projections into Submission storage. |
| Polymorphic context | `{ContextId, ContextType}`, `{AssociationId, AssociationType}`, `{ArtifactId, ArtifactType}`, and related pairs remain scalar fields with no invented foreign key. Indexes must be composite and type-aware. |
| Rubrics/outcomes | Rubric associations use separate owning-context and target pairs. Persisted `RubricCriterion` coexists with serialized rubric data. Outcome group membership and outcome alignment use ContentTags, not an invented direct join. |
| Files | Folder parent/root and attachment-folder relationships are self/reference mappings. `Folder.RootAccountId` is required metadata; user context uses `0`, root-account context uses the account ID, and other contexts use the context root account. |
| Discussions | `DiscussionEntry` replies are self-referential; topic/entry root and parent links require explicit delete behavior. Announcement inheritance remains separate from generic topic metadata. |
| Wikis | Wiki ownership is Course or Group. `RootAccountId` is tenancy metadata, not an Account owner FK; owning Wiki references are stored on Course and Group. WikiPage belongs to Wiki. Page URLs and owner links require explicit indexes/uniqueness after provider selection. |
| Modules | Context modules, progressions, items, prerequisites and completion requirements have SQL mappings. Item and owned-value tables are an MVP storage choice, not Canvas schema parity. Requirement IDs must match module item IDs; SQL does not currently enforce that relationship. |
| Communication | `CommunicationChannel.PseudonymId` and the existing channel/SIS-channel references represent distinct relationships. Preserve them as separate configurations. |
| Grading periods/policies | `GradingPeriodGroup` maps its `RootAccount` navigation through `AccountId`, not its denormalized `RootAccountId`. `LatePolicy.CourseId` is unique; post-policy uniqueness is `(course_id, assignment_id)`, with the null assignment course-default caveat. |

The `CorrectModuleRequirementIdentity` migration replaces the empty completion-requirement table so that its `Id` is supplied rather than generated. It stops before replacing the table when any existing rows are present: IDs generated by the previous mapping cannot be reliably matched to module items without reconciliation. The migration does not modify or delete those rows in that case. Module evaluation still requires trusted completion evidence from a later application integration.

Potential indexes and uniqueness are source-backed work for the next mapping batch, not inferred here. Important candidates include current quiz submissions by `(QuizId, UserId)`, assignment submissions by `(AssignmentId, UserId)`, post policies by `(CourseId, AssignmentId)`, unique late policy by CourseId, and polymorphic context/type pairs. These are separate submission tables and separate constraints. Composite indexes do not replace null-specific policy rules.

## Canvas reconciliation notes

The Domain metadata was built against the pinned Canvas baseline `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`, including the consolidated schema migration `db/migrate/20101210192618_init_canvas_db.rb` and the model/helper sources recorded in `docs/canvas-structure-map.md`.

The following differences are intentional and must remain visible to Infrastructure:

1. Canvas uses polymorphic ID/type associations extensively; relational foreign keys cannot be generated from the ID alone.
2. Several schema columns are nullable while Canvas model validation requires a value. Persistence nullability must follow the schema; application/domain validation remains separate.
3. Canvas JSON coders and serialized rubric/module/outcome data are represented as nullable opaque strings. No native JSON mapping is claimed.
4. Canvas supports soft-deletion/workflow filtering selectively. Deleted rows must not be hidden by a global filter until each query contract is defined.
5. Canvas source inheritance does not determine whether this system uses a discriminator or multiple tables.
6. `Folder.RootAccountId`, `GradingPeriodGroup.AccountId` versus denormalized `RootAccountId`, quiz submission references, rubric associations, and distinct pseudonym/channel links must be configured explicitly rather than inferred by convention.
7. Module evaluation evidence is an explicit domain input/result contract, not persisted Canvas completion state. Broader Canvas events and synchronization remain deferred.

## Application permission/data inventory

Infrastructure later needs to load, but must not implement, the data required by the existing Application boundaries:

| Workflow | Required aggregate data | Authorization distinction |
|---|---|---|
| Publish course | Course, Account, RootAccount, EnrollmentTerm, ownership/state/date fields | Publishing this specific course; not a generic account role check |
| Activate enrollment | Enrollment, its Course, CourseSection, Role, User/RootAccount links | Activating an enrollment in that course; distinct from course publishing |
| Submit work | Assignment, Course, trusted current student enrollment/access, existing student Submission | Submitting to this assignment/course; the request cannot choose another student or supply capabilities |
| Grade submission | Submission, its actual Assignment and Course, grader context | Grading the actual submission resource; no unrelated assignment may be supplied |
| Post grade | Submission, actual Assignment/Course, current grade values | Explicit grade-posting permission; posting is not grading |
| View my grade | trusted current student, requested Assignment/Course, only that student’s Submission | Student-specific resource access and published-value projection only |

Authentication, trusted-user resolution, scoped authorization, and capability issuance remain Application/Infrastructure boundaries. No authorization schema or provider implementation is introduced here.

## Deferred implementation decisions

Before `infra-v1-002`, decide and document:

* connection/secret delivery, naming convention, migrations owner, and transaction/unit-of-work boundary for SQL Server;
* bigint identity generation and handling of private setters/constructors;
* enum conversion and timestamp precision/UTC/generated-value policy;
* explicit configurations for polymorphic pairs, self-references, inheritance, ownership, indexes, uniqueness, and delete behavior;
* serialized payload storage (text versus provider JSON), array storage for `LearningOutcome.RootAccountIds`, and decimal precision;
* whether module payloads are owned JSON/value objects or normalized tables;
* filtered query contracts for workflow/deleted records, including active submissions, active outcomes, active rubric associations, and published grades;
* integration tests against the selected provider and migration review.

Do not add global cascade delete, global soft-delete filters, automatic JSON/entity discovery, or authentication tables without an explicit decision. Persistence, migrations, real authorization implementations, controllers, endpoints, and UI remain deferred.

## Proposed `infra-v1-002`

Select the database provider and connection strategy, add provider-specific package/configuration outside Domain, introduce explicit configurations for the MVP aggregates (`Course`, `Enrollment`, `Assignment`, `Submission`, `Score`, grading policies), add a first migration only after schema review, and test the authorization-facing repository queries. Keep all polymorphic, serialized, inheritance, and soft-delete decisions explicit and covered by mapping tests.
