# Infrastructure structure map

Status: `infra-v1-001` audit and provider-neutral persistence foundation. This document records the current Domain surface and the decisions that must precede provider-specific mappings. It does not change Domain behavior, create a schema, or claim that persistence is implemented.

## Current boundary

The repository currently targets `net11.0`. SQL Server is the selected provider. `src/Infrastructure` contains a SQL Server-backed `LmsDbContext`, typed persistence options, and an Infrastructure DI extension. The context intentionally exposes no `DbSet<T>` and performs no assembly scanning, so Domain types do not become tables accidentally. The development API reads the `Lms` connection string from configuration; production credentials remain external configuration concerns.

The next mapping batch must record SQL Server naming, bigint, timestamp, JSON/text, array, decimal, identity, and migration conventions before adding entity mappings. Infrastructure implementations must remain behind Application ports; authentication and authorization are not persistence models.

## Inventory and proposed storage classification

The source inventory contains 109 current Domain declarations (64 classes/records and 45 enums, including behavior/result declarations). The tables below name every declaration and give its current storage status.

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
| Validation | — | `DomainActor`, `DomainCapability`, `DomainValidationResult` | — |

The table is an inventory, not an authorization to map every class. In particular, module requirement/evidence records, rubric serialized criteria, validation results, grade-visibility projections, and grading/module behavior are not tables in this batch. `Announcement` and enrollment subclasses inherit from persisted base types and require an explicit inheritance decision.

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
| Wikis | Wiki ownership may be course/account/group context; WikiPage belongs to Wiki. Context IDs/types and page URLs require explicit indexes/uniqueness after provider selection. |
| Modules | Context modules and progressions are candidates for tables; completion/prerequisite/item collections are payload/value data for the current MVP. Serialized module state must not be mapped as entities. |
| Communication | `CommunicationChannel.PseudonymId` and the existing channel/SIS-channel references represent distinct relationships. Preserve them as separate configurations. |
| Grading periods/policies | `GradingPeriodGroup` maps its `RootAccount` navigation through `AccountId`, not its denormalized `RootAccountId`. `LatePolicy.CourseId` is unique; post-policy uniqueness is `(course_id, assignment_id)`, with the null assignment course-default caveat. |

Potential indexes and uniqueness are source-backed work for the next mapping batch, not inferred here. Important candidates include current submissions by `(QuizId, UserId)`, post policies by `(CourseId, AssignmentId)`, unique late policy by CourseId, and polymorphic context/type pairs. Composite indexes do not replace null-specific policy rules.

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
