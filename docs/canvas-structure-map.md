# Canvas structure map

This document records how Canvas LMS model files map to the C# Domain project.
Canvas places these models directly in `app/models`; the C# project groups them
by bounded area. State enums stay beside their model and represent workflow
states from the corresponding Canvas model.

| C# file under `C:\LMS\src\Domain\` | Canvas source file |
| --- | --- |
| `Accounts/Account.cs` | `app/models/account.rb` |
| `Accounts/AccountState.cs` | Workflow state from `app/models/account.rb` |
| `Terms/EnrollmentTerm.cs` | `app/models/enrollment_term.rb` |
| `Terms/EnrollmentTermState.cs` | Workflow state from `app/models/enrollment_term.rb` |
| `Courses/Course.cs` | `app/models/course.rb` |
| `Courses/CourseState.cs` | Workflow state from `app/models/course.rb` |
| `Courses/CourseSection.cs` | `app/models/course_section.rb` |
| `Courses/CourseSectionState.cs` | Workflow state from `app/models/course_section.rb` |

## Source references

- [Canvas accounts API](https://developerdocs.instructure.com/services/canvas/resources/accounts)
- [Canvas enrollment term model](https://github.com/instructure/canvas-lms/blob/master/app/models/enrollment_term.rb)
- [Canvas course model](https://github.com/instructure/canvas-lms/blob/master/app/models/course.rb)
- [Canvas sections API](https://developerdocs.instructure.com/services/canvas/resources/sections)

## Domain organization

| Folder | Files |
| --- | --- |
| `Accounts` | `Account.cs`, `AccountState.cs` |
| `Terms` | `EnrollmentTerm.cs`, `EnrollmentTermState.cs` |
| `Courses` | `Course.cs`, `CourseState.cs`, `CourseSection.cs`, `CourseSectionState.cs` |

`CourseSection.NonxlistCourseId` preserves the original course when a section
is cross-listed into another course. Required navigation properties use
`null!` because they are assigned when relationships are created or loaded.

## Identity and account administration

| C# file under `C:\LMS\src\Domain\` | Namespace | Canvas source |
| --- | --- | --- |
| `Users/User.cs` | `Domain.Users` | [`app/models/user.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/user.rb) |
| `Users/UserState.cs` | `Domain.Users` | Workflow state from `app/models/user.rb` |
| `Authentication/Pseudonym.cs` | `Domain.Authentication` | [`app/models/pseudonym.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/pseudonym.rb) |
| `Authentication/PseudonymState.cs` | `Domain.Authentication` | Workflow state from `app/models/pseudonym.rb` |
| `Authentication/AuthenticationProvider.cs` | `Domain.Authentication` | [`app/models/authentication_provider.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/authentication_provider.rb) |
| `Authentication/AuthenticationProviderState.cs` | `Domain.Authentication` | Workflow state from `app/models/authentication_provider.rb` |
| `Roles/Role.cs` | `Domain.Roles` | [`app/models/role.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/role.rb) |
| `Roles/RoleState.cs` | `Domain.Roles` | Workflow state from `app/models/role.rb` |
| `Roles/RoleBaseType.cs` | `Domain.Roles` | Role base types from `app/models/role.rb` |
| `Accounts/AccountUser.cs` | `Domain.Accounts` | [`app/models/account_user.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/account_user.rb) |
| `Accounts/AccountUserState.cs` | `Domain.Accounts` | Workflow state from `app/models/account_user.rb` |

`User` represents a person, while `Pseudonym` represents a login. `AccountUser`
assigns a role to a user within an account; course participation will be
represented separately by enrollment models.

## Course enrollments

| C# file under `src/Domain/` | Canvas source under `app/models/` |
| --- | --- |
| `Enrollments/Enrollment.cs` | [`enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/enrollment.rb) |
| `Enrollments/EnrollmentWorkflowState.cs` | Workflow defined in `enrollment.rb` |
| `Enrollments/StudentEnrollment.cs` | [`student_enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/student_enrollment.rb) |
| `Enrollments/TeacherEnrollment.cs` | [`teacher_enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/teacher_enrollment.rb) |
| `Enrollments/TaEnrollment.cs` | [`ta_enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/ta_enrollment.rb) |
| `Enrollments/DesignerEnrollment.cs` | [`designer_enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/designer_enrollment.rb) |
| `Enrollments/ObserverEnrollment.cs` | [`observer_enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/observer_enrollment.rb) |
| `Enrollments/StudentViewEnrollment.cs` | [`student_view_enrollment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/student_view_enrollment.rb) |

The enrollment hierarchy preserves Canvas’s distinct participation types.
`StudentViewEnrollment` inherits from `StudentEnrollment` for the special test
student used during course previews. The shared enrollment model can later be
mapped to one persistence table with an EF Core type discriminator.

## Contact addresses and notifications

| C# file under `src/Domain/` | Canvas source under `app/models/` |
| --- | --- |
| `Communication/CommunicationChannel.cs` | [`communication_channel.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/communication_channel.rb) |
| `Communication/CommunicationChannelState.cs` | Workflow in `communication_channel.rb` |
| `Communication/CommunicationChannelType.cs` | Channel constants in `communication_channel.rb` |
| `Notifications/Notification.cs` | [`notification.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/notification.rb) |
| `Notifications/NotificationFrequency.cs` | Frequency constants in `notification.rb` |
| `Notifications/NotificationPolicy.cs` | [`notification_policy.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/notification_policy.rb) |

`CommunicationChannel.EffectivePathType` normalizes stored personal-email
channels to the effective email behavior used by Canvas. A channel belongs to
a user and notification policies connect it to notification events.

## Pages and files

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Pages/Wiki.cs` | [`app/models/wiki.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/wiki.rb) |
| `Pages/WikiPage.cs` | [`app/models/wiki_page.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/wiki_page.rb) |
| `Pages/WikiPageWorkflowState.cs` | `wiki_page.rb` and [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/master/lib/canvas/soft_deletable.rb) |
| `Files/Folder.cs` | [`app/models/folder.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/folder.rb) |
| `Files/FolderWorkflowState.cs` | Workflow in `folder.rb` |
| `Files/Attachment.cs` | [`app/models/attachment.rb`](https://github.com/instructure/canvas-lms/blob/master/app/models/attachment.rb) |
| `Files/AttachmentWorkflowState.cs` | Workflow in `attachment.rb` |

`Wiki` groups course pages, while `Folder` and `Attachment` preserve the
hierarchical file structure and its separate upload, availability, visibility,
and access-locking concepts. Polymorphic Canvas ownership remains represented
by `ContextType` and `ContextId`.

## Canvas metadata corrections

- `Folder.RootAccountId` is required. Future folder creation should use `0`
  for user context, the context account ID for root-account context, and the
  context's `RootAccountId` for other supported contexts. Folder creation
  operations are intentionally outside the Domain model change.
- `Folder.WorkflowState` and `Folder.DeletedAt` represent separate metadata:
  workflow state describes folder visibility/lifecycle, while `DeletedAt`
  records the deletion timestamp.
- `CommunicationChannel.PseudonymId` and `Pseudonym.CommunicationChannels`
  provide the structural pseudonym-to-channel relationship. They are distinct
  from `Pseudonym.CommunicationChannelId`/`CommunicationChannel` and
  `Pseudonym.SisCommunicationChannelId`/`SisCommunicationChannel`, which are
  separate login-to-channel relationships. EF Core configuration belongs in
  `Infrastructure` and has not been added here.

## Course modules and content tags

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source or serialized structure |
| --- | --- |
| `Modules/ContextModule.cs` | [`app/models/context_module.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/context_module.rb) |
| `Modules/ContextModuleWorkflowState.cs` | Workflow in `context_module.rb` |
| `Modules/ContextModuleProgression.cs` | [`app/models/context_module_progression.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/context_module_progression.rb) |
| `Modules/ContextModuleProgressionWorkflowState.cs` | Workflow in `context_module_progression.rb` |
| `Modules/ModulePrerequisite.cs` | Serialized `prerequisites` structure in `context_module.rb` |
| `Modules/ModuleCompletionRequirement.cs` | Serialized `completion_requirements` structure in `context_module.rb` |
| `Modules/ModuleItem.cs` | In-memory identity wrapper used by the MVP evaluator |
| `Modules/ModuleIncompleteRequirement.cs` | Serialized progression requirement data |
| `Content/ContentTag.cs` | [`app/models/content_tag.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/content_tag.rb) |
| `Content/ContentTagWorkflowState.cs` | Workflow in `content_tag.rb` |

`ContentTag` represents module items and retains the shared Canvas association
model. Module items are ordered by `Position`, then item ID during MVP
evaluation; the Domain collection alone does not enforce that ordering. A
module's prerequisites and completion requirements are serialized value data in Canvas.
This LMS persists them in separate owned SQL tables as an MVP-specific mapping.
The MVP evaluator matches requirement
IDs and evidence to the explicit module-item identity; it never falls back to
underlying `ContentId`, so page and assignment records sharing a content ID
remain distinct. This is an explicit in-memory identity policy for this batch.

The MVP supports `must_complete`, `min_score`, and `min_percentage`. A null or
zero `RequirementCount` means all required items; a positive value supplies a
count threshold. Numeric thresholds and evidence must be finite. Canvas's
broader `must_view`, `must_mark_done`, `must_contribute`, `must_submit`, and
completion-event vocabulary remain deferred; `CompletionEvents` still
preserves the source's comma-separated representation.

`ContextModuleProgression` is intended to have one record per `UserId` and
`ContextModuleId`. `Current` means the evaluation is current, not that the
student is viewing the module. `LockVersion` supports optimistic concurrency,
and `CompletedAt` is maintained by progression operations. `ContentTag`
preserves polymorphic `ContextId`/`ContextType` ownership, nullable
`ContentId`, and string `ContentType` so tableless `ExternalUrl` and
`ContextModuleSubHeader` items can use `ContentId = 0`. Module-item creation
will set `TagType` to `context_module`.

Model/schema defaults and creation-operation publishing decisions remain
separate concerns. Outcome, rubric, cloning, and external-tool-specific
`ContentTag` metadata, as well as persistence mappings, migrations, and full
Canvas progression reconciliation remain out of this Domain batch.

## Assignments and submissions

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Assignments/AbstractAssignment.cs` | [`app/models/abstract_assignment.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/abstract_assignment.rb) |
| `Assignments/Assignment.cs` | [`app/models/assignment.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/assignment.rb) |
| `Assignments/AssignmentWorkflowState.cs` | Workflow in `abstract_assignment.rb` |
| `Assignments/AssignmentGroup.cs` | [`app/models/assignment_group.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/assignment_group.rb) |
| `Assignments/AssignmentGroupWorkflowState.cs` | Workflow in `assignment_group.rb` and `lib/canvas/soft_deletable.rb` |
| `Submissions/Submission.cs` | [`app/models/submission.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/submission.rb) |
| `Submissions/SubmissionWorkflowState.cs` | Workflow in `submission.rb` |

`AbstractAssignment` contains shared assignment metadata and `Assignment`
inherits it so future specialized assignment types can use a persistence
discriminator without a mutable Domain `Type` property. Assignment and group
ownership currently supports Course through `ContextId` and `ContextType`.
Assignment groups initialize as `Available`, while assignments initialize as
`Published`; creation operations may explicitly choose `Unpublished`.

`GradingType` supports `points`, `percent`, `letter_grade`, `gpa_scale`,
`pass_fail`, and `not_graded`. `SubmissionTypes` remains comma-separated to
support multiple methods. `AllowedAttempts` uses `-1` for unlimited attempts,
and `AllowedExtensions` is serialized value data. The `GradingType` and
`SubmissionTypes` initializers represent common source callback defaults, not
both database column defaults. Nullable `PointsPossible` remains distinct from
zero.

Canvas declares `Submitted` first for submissions, but empty submissions are
inferred as `Unsubmitted`; the C# initializer makes that empty-record default
explicit. `Attempt` remains nullable. Future persistence requires one current
row per `UserId` and `AssignmentId`, not one row per attempt. `Grade` is
textual, `Score` is numeric, and null score differs from zero. `PostedAt` is
independent of grading workflow state.

`AttachmentId` is a separate attachment reference used primarily for
URL-submission screenshots; it does not represent all uploaded files.
`AttachmentIds` preserves comma-separated uploaded attachment metadata.
`GraderId` remains a nullable signed scalar because Canvas uses negative IDs for
automatic graders, so it is not always an ordinary `User` foreign key.
`LatePolicyStatus` supports null, `none`, `missing`, `late`, and `extended`.
`PointsDeducted` is intended for decimal precision 6 and scale 2 when mapped.
Assignment and submission timestamps are nullable in the pinned schema, and
neither source table has a `DeletedAt` column.

Specialized assignment subclasses and discussion checkpoints, differentiated
assignment overrides, rubrics and grading standards, group-category
relationships, submission comments and attempt/version history, grade posting
policies and calculations, moderation, plagiarism, integration payloads, LTI
operations, persistence mappings, and database constraints remain deferred.

## Discussions and announcements

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Discussions/DiscussionTopic.cs` | [`app/models/discussion_topic.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/discussion_topic.rb) |
| `Discussions/DiscussionTopicWorkflowState.cs` | Workflow in `discussion_topic.rb` |
| `Discussions/Announcement.cs` | [`app/models/announcement.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/announcement.rb) |
| `Discussions/DiscussionEntry.cs` | [`app/models/discussion_entry.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/discussion_entry.rb) |
| `Discussions/DiscussionEntryWorkflowState.cs` | Workflow in `discussion_entry.rb` |

`Announcement` inherits `DiscussionTopic`, matching Canvas's shared
`discussion_topics` table and workflow. Canvas rejects `Unpublished` for
announcements through validation even though the shared workflow includes that
state; announcement validation and message-presence validation remain future
operations.

Discussion topics and announcements preserve Course and Group ownership with
`ContextId` and `ContextType`. Entries obtain their ownership through their
topic. The optional `Assignment` relationship supports graded discussions;
assignment due dates remain on the assignment, separate from topic publication
and availability dates.

`ParentId` identifies an immediate reply parent and `RootEntryId` identifies
the top ancestor. `DiscussionSubentries` and
`FlattenedDiscussionSubentries` intentionally represent those distinct
self-referencing relationships. `QuotedEntry` is a third, separate entry
relationship. Author, editor, and pinning identities remain distinct, and
anonymous presentation does not remove stored `UserId` values.

`DiscussionType` remains nullable and supports `side_comment`, `not_threaded`,
`threaded`, and `flat`; Canvas's getter fallback and creation defaults belong
to later operations. `SortOrder` defaults to `desc` and also supports `asc`
and the participant placeholder `inherit`. Boolean defaults, `Legacy = true`,
nullable rating metadata, and nullable hierarchy metadata preserve the source
distinctions. Collection initialization does not enforce ordering.

Read state is per user and is intentionally not represented by shared topic or
entry properties. Participant read state, subscriptions, unread counts, entry
version history, group-category models and group-topic creation, section
visibility and assignment overrides, discussion checkpoint assignments, reply
pin ordering and rating interactions, podcasts, external feeds, summaries,
insights, publishing, validation, permissions, announcement delivery,
persistence configuration, and migrations remain deferred.

## Groups and group memberships

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Groups/Group.cs` | [`app/models/group.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/group.rb) |
| `Groups/GroupWorkflowState.cs` | Workflow in `group.rb` |
| `Groups/GroupCategory.cs` | [`app/models/group_category.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/group_category.rb) |
| `Groups/GroupMembership.cs` | [`app/models/group_membership.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/group_membership.rb) |
| `Groups/GroupMembershipWorkflowState.cs` | Workflow in `group_membership.rb` |

`GroupCategory` uses timestamp-based deletion through `DeletedAt` and does not
have a workflow enum. Groups use `Available`/`Deleted`; memberships use
`Accepted`, `Invited`, `Requested`, `Rejected`, and `Deleted`. `Accepted`
represents participating membership, while nondeleted membership queries are
broader.

Group and category ownership supports Course or Account through
`ContextId`/`ContextType`. `AccountId` and `RootAccountId` remain separate
denormalized account relationships; the context-account association does not
introduce a `ContextAccount` context type. Group-owned wikis use `Group.WikiId`
and `Wiki.Group`; no `Wiki.GroupId` was added.

`AssignmentGroup` remains a gradebook grouping, separate from
`GroupCategory`, which is a group set. Submissions can reference a `Group`,
while users reach groups through explicit `GroupMembership` entities.
`Group.LeaderId` and nullable `GroupMembership.Moderator` represent distinct
leadership concepts.

Nullable settings and callback-derived defaults are preserved: `JoinLevel`,
`IsPublic`, membership `Moderator`, and SIS metadata remain nullable;
`DefaultView` defaults to `feed`, while Canvas creation supplies other values
such as `invitation_only` and `false` for public status. `SelfSignup` supports
null, `enabled`, and `restricted`; `AutoLeader` supports null, `first`, and
`random`. `Role` is category metadata, not the account-permission `Role`
entity.

`NonCollaborative` identifies differentiation-tag use of the shared Group and
GroupCategory models. It is intended to be immutable after persistence.
Future validation must keep group/category flags consistent; noncollaborative
groups must be course-owned, private, leaderless, and cannot own collaborative
content such as wikis or discussions. These rules are not implemented here.
Future persistence requires uniqueness on `GroupId`/`UserId` for nondeleted
memberships, with invited, requested, and rejected rows still occupying that
pair.

Deferred scope includes UUID generation and creation defaults, invitations and
join requests, self-signup and category limits, automatic distribution and
leader selection, differentiation-tag validation and permissions, SIS imports
and serialized stuck-SIS fields, group content operations and cascades,
persistence mappings, query filtering, indexes, and migrations.

## Classic quizzes

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Quizzes/Quiz.cs` | [`app/models/quizzes/quiz.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/quizzes/quiz.rb) |
| `Quizzes/QuizWorkflowState.cs` | Workflow in `quiz.rb` |
| `Quizzes/QuizGroup.cs` | [`app/models/quizzes/quiz_group.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/quizzes/quiz_group.rb) |
| `Quizzes/QuizQuestion.cs` | [`app/models/quizzes/quiz_question.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/quizzes/quiz_question.rb) |
| `Quizzes/QuizQuestionWorkflowState.cs` | Workflow in `quiz_question.rb` |

`QuizData` and `QuizQuestion.QuestionData` are bounded C# metadata
representations of opaque serialized Canvas payloads. They are not native JSON
columns, are not assumed to be directly parseable JSON, and do not implement
Canvas's Ruby serializers or custom accessors. `QuestionData` contains the
editable question structure; `QuizData` contains the generated
published/rendered snapshot.

Raw `QuizType` values are `practice_quiz`, `assignment`, `graded_survey`, and
`survey`. Creation operations may supply `assignment`, `keep_highest`, and
`1` for `AllowedAttempts`; those nullable properties intentionally remain
without C# initializers. `AllowedAttempts = -1` means unlimited attempts,
`TimeLimit` is measured in minutes, and nullable `PointsPossible` remains
distinct from zero. `UnpublishedQuestionCount` is nullable with a source
schema default of zero. `Quiz` retains `DueAt` separately from its optional
assignment relationship.

Quiz and question positions participate in root and grouped ordering, while
initialized collections do not enforce ordering. `QuizId` is immutable after
persistence for groups and questions, root questions have null
`QuizGroupId`, and generated-question uniqueness will later use the conditional
`AssessmentQuestionId`/`QuizGroupId`/`DuplicateIndex` tuple when both foreign
keys are populated.

`Quiz.WorkflowState.Available` is the Canvas published state. Quiz assignment
ownership uses `AbstractAssignment`, distinct from the concrete Assignment
relationship used by discussions. `ContentTag` continues to use its
polymorphic `ContentId`/`ContentType` representation; Canvas's quiz content
discriminator is `Quizzes::Quiz`.

Typed question payloads and serializers, assessment questions and banks, quiz
publication and rendered snapshots, attempts and quiz submissions, versions
and answer data, grading and regrading, question selection and ordering,
availability validation, assignment synchronization, lockdown-browser
integration, overrides, permissions, persistence configuration, and migrations
remain deferred.

## Assessment question banks and reusable questions

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Assessments/AssessmentQuestionBank.cs` | [`app/models/assessment_question_bank.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/assessment_question_bank.rb) |
| `Assessments/AssessmentQuestionBankWorkflowState.cs` | Workflow in `assessment_question_bank.rb` |
| `Assessments/AssessmentQuestion.cs` | [`app/models/assessment_question.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/assessment_question.rb) |
| `Assessments/AssessmentQuestionWorkflowState.cs` | Workflow in `assessment_question.rb` |
| `Assessments/AssessmentQuestionBankUser.cs` | [`app/models/assessment_question_bank_user.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/assessment_question_bank_user.rb) |

`AssessmentQuestionBank` supports nullable Course/Account context metadata,
root-account ownership, and timestamp-based deletion. `AssessmentQuestion`
derives authoritative context ownership through its bank; its nullable bank ID,
root-account ID, timestamps, and workflow preserve legacy schema states.
Canvas validation requires a bank even though the legacy column permits null.
`IndependentlyEdited` remains eligible for question selection, while active
question scopes exclude deleted and SQL-null workflow rows.

Question ordering is by `Name`, `Position`, then `CreatedAt`; collection
initialization does not enforce that ordering. `AssessmentQuestionBankUser` is
a bookmark/read-access link with no workflow state, `DeletedAt`, or invented
unique composite constraint. `QuestionData` remains nullable opaque serialized
text, and question versioning remains in Canvas's shared version infrastructure.
Defaults dependent on context or question payload remain creation-operation
behavior. Quiz groups retain their existing `AssessmentQuestionBankId`, and
quiz questions retain `AssessmentQuestionId` and `AssessmentQuestionVersion`.

Serializers, question selection, authentication and authorization operations,
version processing, EF Core configuration, migrations, and runtime behavior
remain deferred.

## Classic quiz submissions and events

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Quizzes/QuizSubmission.cs` | [`app/models/quizzes/quiz_submission.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/quizzes/quiz_submission.rb) |
| `Quizzes/QuizSubmissionWorkflowState.cs` | Workflow in `quiz_submission.rb` |
| `Quizzes/QuizSubmissionEvent.cs` | [`app/models/quizzes/quiz_submission_event.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/quizzes/quiz_submission_event.rb) |

`QuizSubmission` represents the current record identified by the unique
`QuizId`/`UserId` pair; nullable `UserId` supports anonymous participants.
Attempts are historical versions rather than separate current-table rows.
`QuizVersion` is numeric metadata, not an entity or foreign key. `QuizId` and
`UserId` are immutable after persistence, and quiz context/assignment are
obtained through `Quiz`. The source `GraderId` is transient and is therefore
not duplicated as Domain metadata here.

The C# workflow uses `Untaken`, `PendingReview`, `Complete`, `SettingsOnly`,
and `Preview`, with `Untaken` as the initializer. Canvas's `completed?` helper
includes both `PendingReview` and `Complete`; completion and final grading are
separate concerns. `QuizSubmissionQuestion` is an API representation, not a
persisted entity.

`QuizData` and `SubmissionData` remain nullable opaque serialized text.
`FudgePoints` is represented as nullable integer metadata with a zero
initializer because that is the type/default in the pinned consolidated schema;
Canvas grading code also assigns floating-point values, which is an intentional
source/schema discrepancy deferred to grading and persistence design.

`QuizSubmissionEvent.EventData` is nullable JSON text. Canvas explicitly uses a
JSON coder for the source field, but it is not modeled here as a native JSON
database column. `EventType` remains a string, and `CreatedAt` is initialized
to the current UTC timestamp for new events. Explicitly supplied or materialized
timestamps still overwrite that initializer.

`QuizSubmission.SubmissionId` and `Submission.QuizSubmissionId` are two
distinct stored references. Future EF mappings must configure them separately;
the Domain model does not assume they form one inverse foreign-key pair.

Deferred scope includes grading, answer parsing, timers, moderation, token
generation, assignment synchronization, attempt/version processing, event
partitioning, EF mappings, migrations, endpoints, and UI.

## Rubrics

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Rubrics/Rubric.cs` | [`app/models/rubric.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/rubric.rb) |
| `Rubrics/RubricWorkflowState.cs` | Workflow in `rubric.rb` |
| `Rubrics/RubricAssociation.cs` | [`app/models/rubric_association.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/rubric_association.rb) |
| `Rubrics/RubricAssociationWorkflowState.cs` | `rubric_association.rb` and `lib/canvas/soft_deletable.rb` |
| `Rubrics/RubricAssessment.cs` | [`app/models/rubric_assessment.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/rubric_assessment.rb) |

Rubrics support Course and Account context ownership, with an optional author
and optional source-rubric reference represented by `SourceRubric`. A rubric's
assessments are reached through active `RubricAssociations`; this Domain batch
does not introduce an unfiltered direct rubric-to-assessments relationship.
Association ownership (`ContextId`/`ContextType`) is separate from its target
(`AssociationId`/`AssociationType`), whose supported types are Account,
Course, and Assignment. Assessments use `ArtifactId`/`ArtifactType` for
Submission, Assignment, or `ModeratedGrading::ProvisionalGrade`.

`RubricAssessment.UserId` identifies the assessed person and nullable
`AssessorId` identifies the evaluator. Canvas source validation requires an
assessor even though the Domain metadata preserves nullable assessor state.
`RubricAssociation` uses `Active`/`Deleted`; `Rubric` uses `Active`,
`Archived`, `Draft`, and `Deleted`; `RubricAssessment` has no workflow state.
All three use nonnullable timestamps and no `DeletedAt` column.

Nullable floating-point values are represented as `double?`. `Rubric.Reusable`,
`Rubric.ReadOnly`, and `Rubric.Public` are nullable columns with a `false`
initializer; `Rubric.AssociationCount` is nullable with a zero initializer.
`Rubric.HidePoints` is nonnullable with a `false` default. `FreeFormCriterionComments`
and `HideScoreTotal` remain nullable without false initializers, and
`ContextCode`/`MigrationId` remain nullable strings. The removed
`AssessmentCount` property has no corresponding persisted property in this
pinned model/schema.

`RubricAssociation.Bookmarked`, `HidePoints`, and `HideOutcomeResults` are
nullable columns initialized to `true`, `false`, and `false` respectively;
`UseForGrading` and `HideScoreTotal` remain nullable without initializers, and
`Url` is nullable. `RubricAssessment.UserId` and `User` are nullable metadata,
while `HidePoints` is nonnullable with a `false` default. These distinctions
separate nullable columns that have source defaults from nonnullable columns.
`RatingOrder` defaults to `descending`, and `ButtonDisplay` defaults to
`numeric`.
`Data` and `SummaryData` remain nullable opaque serialized payloads. The pinned
Canvas source also has a persisted `RubricCriterion` entity, now represented by
`RubricCriterion`; it coexists with serialized rubric data. Criterion
reconciliation remains deferred.

Criterion reconciliation, grading, peer/self-assessment operations, outcome
tracking, permissions, imports, serializers, version processing, cascades,
EF configuration, migrations, endpoints, and UI remain deferred.

## Learning outcomes and persisted rubric criteria

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Outcomes/LearningOutcome.cs` | [`app/models/learning_outcome.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/learning_outcome.rb) |
| `Outcomes/LearningOutcomeWorkflowState.cs` | Workflow in `learning_outcome.rb` |
| `Outcomes/LearningOutcomeGroup.cs` | [`app/models/learning_outcome_group.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/learning_outcome_group.rb) |
| `Outcomes/LearningOutcomeGroupWorkflowState.cs` | Workflow in `learning_outcome_group.rb` |
| `Rubrics/RubricCriterion.cs` | [`app/models/rubric_criterion.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/rubric_criterion.rb) |
| `Rubrics/RubricCriterionWorkflowState.cs` | `rubric_criterion.rb` and [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/lib/canvas/soft_deletable.rb) |

The pinned consolidated schema defines nullable Account/Course outcome context,
global outcomes with null context, nullable `ContextCode`, `MigrationId`,
`VendorGuid`, `OutcomeImportId`, `CalculationMethod`, `CalculationInt`, and
`ArchivedAt`, plus nonnullable `ShortDescription`, timestamps, and workflow
state. `RootAccountIds` is preserved as nullable `long[]?`, so null and an empty
array remain distinct. `CalculationInt` maps the schema smallint to `short?`.
Calculation defaults remain context/feature-dependent creation behavior. `Data`
is nullable opaque serialized outcome data; points, mastery, and ratings remain
inside its `rubric_criterion` structure rather than becoming invented scalar
columns. Outcomes use `Active`, `Archived`, `Retired`, and `Deleted`, with
`Active` initialized, and have no `DeletedAt` column.

Outcome groups preserve nullable context/global ownership, `RootAccountId`,
`MigrationId`, `VendorGuid`, `OutcomeImportId`, `ArchivedAt`, and the distinct
optional `LearningOutcomeGroupId`, `RootLearningOutcomeGroupId`, and
`SourceOutcomeGroupId` references. `ParentOutcomeGroup` is the navigation for
the stored parent FK; root and source/destination hierarchy navigations remain
separate. Groups use `Active`, `Archived`, and `Deleted`, with `Active`
initialized. `Title` is required by the pinned schema and model validation and
is represented as nonnullable C# metadata initialized to `string.Empty`;
runtime presence validation remains deferred. Groups have no `DeletedAt` column.

Outcome-group membership is represented by `ContentTag` records with
`TagType = learning_outcome_association`; the group is identified through
`AssociatedAsset`. Outcome alignments are separate `ContentTag` records with
`TagType = learning_outcome` and `LearningOutcomeId`. This batch does not add a
direct `LearningOutcomeGroupId` to `LearningOutcome` or invent a new join table.
Active outcome queries exclude `Archived` and `Deleted` while retaining
`Retired`; query behavior remains deferred.

`RubricCriterion` is a persisted entity in addition to serialized rubric
criteria. It preserves required `RubricId`, `RootAccountId`, `CreatedById`,
`Order`, and decimal `Points`; optional `LearningOutcomeId`, `DeletedById`, and
decimal `MasteryPoints`; nullable description fields; nonnullable timestamps;
and nonnullable `CriterionUseRange`/`IgnoreForScoring` flags defaulting to false.
Its `Active`/`Deleted` workflow is initialized to `Active`, with no `DeletedAt`
column. `Rubric.RubricCriteria` coexists with the existing serialized `Data`
payload; synchronization between the two representations is deferred.

ContentTag alignment/result metadata and outcome-result relationships are
represented structurally. Calculation and mastery recording, query filtering,
criterion reconciliation, imports, permissions, versions, serializers, EF
configuration, migrations, endpoints, and UI remain deferred.

## Outcome alignments and outcome results

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Outcomes/LearningOutcomeResult.cs` | [`app/models/learning_outcome_result.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/learning_outcome_result.rb) |
| `Outcomes/LearningOutcomeResultWorkflowState.cs` | Workflow in `learning_outcome_result.rb` and [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/lib/canvas/soft_deletable.rb) |
| `Outcomes/LearningOutcomeQuestionResult.cs` | [`app/models/learning_outcome_question_result.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/learning_outcome_question_result.rb) |
| `Content/ContentTag.cs` | [`app/models/content_tag.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/content_tag.rb) |

`LearningOutcomeResult` preserves nullable context, association, alignment,
outcome, user, artifact, associated-asset, and root-account IDs; their string
discriminators; nullable scores, mastery values, attempts, and assessment
timestamps; and required creation/update timestamps. `HidePoints` and `Hidden`
are required booleans initialized to false. Its workflow is `Active`/`Deleted`,
initialized to `Active`, with no `DeletedAt` column. `Alignment` uses
`ContentTagId`; no separate `AlignmentId` is introduced.

The association, artifact, and associated-asset ID/type pairs remain distinct
polymorphic metadata. Association types include `RubricAssociation`,
`Assignment`, `Quizzes::Quiz`, and `LiveAssessments::Assessment`; artifact types
include `RubricAssessment`, `Submission`, `Quizzes::QuizSubmission`, and
`LiveAssessments::Submission`; associated-asset types include
`AssessmentQuestion`, `Assignment`, `Quizzes::Quiz`, and
`LiveAssessments::Assessment`. Context metadata remains the Course context;
concrete LiveAssessments models are deferred.

`LearningOutcomeQuestionResult` preserves nullable parent-result, outcome,
associated-asset, and root-account metadata, nullable scores, mastery values,
attempt, and timestamps, plus required creation/update timestamps. It has no
workflow state, user, hidden, or persisted `HidePoints`; Canvas delegates
`HidePoints` to the parent result. The associated asset remains polymorphic and
supports `AssessmentQuestion`.

`ContentTag` now preserves nullable `LearningOutcomeId`, `MasteryScore`,
`RubricAssociationId`, `AssociatedAssetId`, and `AssociatedAssetType`, plus
the learning-outcome result collection. Alignments use `TagType =
learning_outcome` and `LearningOutcomeId`. Group membership links use
`TagType = learning_outcome_association`, `ContentType = LearningOutcome`,
`ContentId`, and the associated-asset pair pointing to `LearningOutcomeGroup`.
`ContentId` and `LearningOutcomeId` are distinct; `AssociatedAssetType` also
supports `Lti::ResourceLink`. `RubricAssociationId` is schema metadata only and
does not gain a navigation from the pinned model.

`LearningOutcome` exposes `LearningOutcomeResults` and `Alignments`, while
`LearningOutcomeGroup` exposes `ChildOutcomeLinks`. The source filters
alignments to nondeleted `learning_outcome` tags and child links to
`learning_outcome_association` tags whose content type is `LearningOutcome`;
collection initialization does not enforce those filters.

The result uniqueness index is exactly
`(user_id, content_tag_id, association_id, association_type,
associated_asset_id, associated_asset_type)` and has no workflow filter. No
`UserId` plus `LearningOutcomeId` uniqueness is inferred. Both result models
use Canvas's shared `simply_versioned` infrastructure; attempt/version entities
are deferred. Percent is persisted, but calculations, mastery scales, duplicate
reconciliation, callback inference, rollups, and lifecycle behavior remain
deferred, as do EF configuration, migrations, services, endpoints, and UI.

## Grading standards and grading policies

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Grading/GradingStandard.cs` | [`app/models/grading_standard.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/grading_standard.rb) |
| `Grading/GradingStandardWorkflowState.cs` | Workflow in `grading_standard.rb` and [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/lib/canvas/soft_deletable.rb) |
| `Grading/PostPolicy.cs` | [`app/models/post_policy.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/post_policy.rb) |
| `Grading/LatePolicy.cs` | [`app/models/late_policy.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/late_policy.rb) |

`GradingStandard` preserves required polymorphic owning context through
`ContextId`/`ContextType`, nullable user/root-account metadata, nullable
serialized `Data`, nullable usage/version metadata, and nullable title,
context-code, and migration fields. `PointsBased` defaults to false and
`ScalingFactor` defaults to `1m`; the source decimal precision is 5,2. Its
workflow is `Active`, `Deleted`, or `Archived`, initialized to `Active`, with
no `DeletedAt`. `Assignments` targets concrete `Assignment` records, matching
Canvas's inferred association class. `Courses` and `Accounts` are selection
collections distinct from `ContextAccount`/`ContextCourse`, which represent
alternative owners selected by the shared `ContextId`/`ContextType` pair.
Persistence must map these owner alternatives explicitly without introducing
`ContextAccountId`/`ContextCourseId` columns or pairing the ownership
navigations with the selection collections. Version fallback and data upgrade
behavior remain deferred, and grading bands are not modeled.

`PostPolicy` preserves nullable `CourseId`, `AssignmentId`, and `RootAccountId`,
with `PostManually` defaulting to false and required timestamps. Canvas's model
requires a course, but the schema permits a null `CourseId`; the course may be
inferred from the assignment. Its exact unique index is `(course_id,
assignment_id)`, which alone does not guarantee one course-default row when
`AssignmentId` is null. Course policies are scoped as default policies where
`assignment_id IS NULL`, assignment policies where it is non-null, and all
course policies through `PostPolicies`. No workflow, deletion timestamp, or
extra policy-ID columns are introduced.

`LatePolicy` preserves required `CourseId`, nullable `RootAccountId`, required
timestamps, and the source defaults for deduction flags and decimal values.
Decimal settings use precision 5,2. `LateSubmissionInterval` remains a string
supporting `day` and `hour`. `Course.LatePolicy` represents the unique
CourseId relationship; no `LatePolicyId` column is added.

`AbstractAssignment.GradingStandardId` is reused with a nullable
`GradingStandard` navigation, and `PostPolicy.AssignmentId` supplies the
assignment post-policy relationship. `Course.GradingStandardId` remains
nullable without an initializer, matching the source column's lack of a
default. Null leaves the course-specific scheme unset and permits account
inheritance where applicable; `0` explicitly selects the built-in scheme.
Canvas assigns zero when enabling a course scheme in
[`Course#grading_standard_enabled=`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/course.rb#L3043).
Assignment grading-standard IDs can also contain zero through
[`Course#set_concluded_assignments_grading_standard`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/course.rb#L2431).
Neither sentinel reference requires a stored row with ID zero.
`Account.GradingStandardId` instead has an ordinary nullable foreign key in
the source schema; persistence must preserve this distinction. `Course` and
`Account` each select a grading standard separately from the standard's
owning context. `Course.PostPolicies` and `Course.LatePolicy` are structural
collections/navigations only.

Grade conversion, grading-scheme validation and upgrades, usage counting,
inheritance, deductions, policy application, grade posting, scheduled
feedback, callbacks, permissions, query filtering, EF configuration,
migrations, endpoints, and UI remain deferred.

## Grading periods

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Grading/GradingPeriodGroup.cs` | [`app/models/grading_period_group.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/grading_period_group.rb) |
| `Grading/GradingPeriodGroupWorkflowState.cs` | Workflow in `grading_period_group.rb` and [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/lib/canvas/soft_deletable.rb) |
| `Grading/GradingPeriod.cs` | [`app/models/grading_period.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/grading_period.rb) |
| `Grading/GradingPeriodWorkflowState.cs` | Workflow in `grading_period.rb` and `lib/canvas/soft_deletable.rb` |

`GradingPeriodGroup` preserves nullable `AccountId`, `CourseId`,
`RootAccountId`, `Title`, and `Weighted`; `DisplayTotalsForAllGradingPeriods`
defaults to false, while `Weighted` remains nullable without an initializer.
Groups use `Active`/`Deleted`, initialized to `Active`, with no `DeletedAt`.
Canvas maps the `RootAccount` association through `AccountId`; the separate
`RootAccountId` is denormalized metadata and must not be treated as that
navigation's FK. Active groups validate exactly one of AccountId/CourseId, and
account ownership requires an active root account; those rules remain deferred.
Course-owned groups represent legacy metadata. `GradingPeriods` includes all
states, so active-only use requires query filtering. No unique group-per-course
constraint is inferred.

`GradingPeriod` preserves required `GradingPeriodGroupId`, `StartDate`,
`EndDate`, timestamps, and workflow state, plus nullable `Title`, `CloseDate`,
`Weight`, and `RootAccountId`. Dates remain `DateTimeOffset`; no `DateOnly`,
CourseId, AccountId, EnrollmentTermId, or separate weight entity is added.
Title and CloseDate remain nullable schema metadata despite source presence
validation. The period has an initialized `Submissions` collection; the source
period-to-submissions association is active-submission filtered, but the Domain
collection does not enforce that filter.

`EnrollmentTerm.GradingPeriodGroupId` and `Submission.GradingPeriodId` are
nullable structural references. `Course.GradingPeriodGroups` and
`Account.GradingPeriodGroups` preserve the source collections, while no direct
term-to-period join entity is introduced. Enrollment-level score metadata is
described in the following section.

Ownership and date validation, CloseDate inference from EndDate, overlap and
minute-level comparisons, current/open/closed/last classification, course-to-
enrollment-term inheritance, score recomputation, submission period assignment,
callbacks, deletion cleanup, permissions, EF configuration, migrations,
endpoints, and UI remain deferred.

## Gradebook scores and calculation metadata

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Grading/Score.cs` | [`app/models/score.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/score.rb) |
| `Grading/ScoreWorkflowState.cs` | Workflow from [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/lib/canvas/soft_deletable.rb) |
| `Grading/ScoreMetadata.cs` | [`app/models/score_metadata.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/score_metadata.rb) |
| `Grading/ScoreMetadataWorkflowState.cs` | Workflow from `lib/canvas/soft_deletable.rb` |

`Score` stores an enrollment-level gradebook result, distinct from the
numeric result on one `Submission` or `RubricAssessment`. Enrollment is
required; the user and course are reached through that enrollment, so no
extra `UserId` or `CourseId` column is introduced. Optional period and
assignment-group references select the score's scope.

| Scope | `CourseScore` | `GradingPeriodId` | `AssignmentGroupId` |
| --- | --- | --- | --- |
| Whole course | true | null | null |
| Grading period | false | populated | null |
| Assignment group | false | null | populated |

Canvas rejects simultaneous period and assignment-group scopes.
`CourseScore` preserves the schema default of false; Canvas's validation
callback infers it from the absence of both optional scope references.
That inference and scope validation remain future operations, not property
initializers.

Current/final scores, their unposted equivalents, separate stored
point/total values, and the override are all nullable `double` metadata.
Null remains distinct from zero, including a valid zero `OverrideScore`.
Unposted totals include unposted grades; they are not totals of only hidden
grades. Stored point/total values must not be inferred by simply copying
score values or summing submission scores, since weighting affects their
meaning. Grade labels are derived through the course's grading scheme,
not persisted as extra Score fields.

`RootAccountId`, `CustomGradeStatusId`, and score timestamps remain
nullable. The optional custom-grade-status navigation is described below.
Both score models use `Active`/`Deleted` workflows,
initialized to `Active`, with no `DeletedAt` columns.

The pinned [score schema](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/db/migrate/20101210192618_init_canvas_db.rb#L4703)
defines three separate uniqueness rules:

- `EnrollmentId`/`GradingPeriodId` where the period is non-null.
- `EnrollmentId`/`AssignmentGroupId` where the assignment group is non-null.
- `EnrollmentId` where `CourseScore` is true.

These indexes have no workflow filter; deleted rows still occupy those
keys. They are documented persistence requirements, not implemented indexes.

`ScoreMetadata` is an optional one-to-one child of `Score`; its required
`ScoreId` is unique. `CalculationDetails` represents the source's native,
required JSON object with its empty-object default using the framework's
`JsonObject`. It is not opaque Rails-serialized text. The empty object
preserves the schema default rather than claiming a completed calculation;
Canvas's calculation-detail presence validation remains deferred.
Metadata timestamps are nonnullable.

`Enrollment.Scores`, `GradingPeriod.Scores`, and `AssignmentGroup.Scores`
preserve the structural relationships. Canvas filters the source score
collections to active rows; these Domain collections do not perform query
filtering.

Grade calculation and recomputation, weighting and drop rules, late/missing
deductions, period assignment, grading-scheme conversion, grade overrides,
posting and visibility decisions, custom-status operations, calculation-detail
production, lifecycle cascades, validation, permissions, JSON persistence
and change tracking, EF configuration, migrations, endpoints, and UI remain
deferred.

## Custom grade statuses

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

| C# file under `src/Domain/` | Canvas source |
| --- | --- |
| `Grading/CustomGradeStatus.cs` | [`app/models/custom_grade_status.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/custom_grade_status.rb) |
| `Grading/CustomGradeStatusWorkflowState.cs` | Workflow from [`lib/canvas/soft_deletable.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/lib/canvas/soft_deletable.rb) |

`CustomGradeStatus` preserves required root-account ownership, creator,
name, color, timestamps, and workflow state, plus an optional deleting user.
`CreatedBy` and `DeletedBy` identify users, not account-user role assignments.
`RootAccountId` is the owning account reference; no additional `AccountId`
column is introduced. The workflow is `Active`/`Deleted`, initialized to
`Active`, with no `DeletedAt` column.

The pinned [consolidated schema](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/db/migrate/20101210192618_init_canvas_db.rb#L1971)
defines required `AppliesToSubmissions`, `AppliesToFinalGrade`, and
`AllowFinalGradeValue` flags, all defaulting to true. Name and color have
schema length limits of 14 and 7 respectively; nonnullable C# strings are
initialized to `string.Empty`, without claiming runtime presence validation.

`Icon` remains a nullable string without an initializer, matching the later
[`add_icon_to_custom_grade_statuses` migration](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/db/migrate/20260112133726_add_icon_to_custom_grade_statuses.rb),
which adds a nullable column of length 10 with no database default. Canvas
permits `custom-1`, `custom-2`, and `custom-3`, assigns an unused icon before
creation, and validates its presence on update. Neither a fixed first-icon
default nor a nonnullable column is inferred from the backfill migration.

`Account.CustomGradeStatuses`, `CustomGradeStatus.Submissions`, and
`CustomGradeStatus.Scores` preserve the source collections without adding
active-only filtering. `Submission.CustomGradeStatusId` and the existing
`Score.CustomGradeStatusId` are separate nullable references, each with an
optional navigation. A submission status does not automatically set a final
grade's status or vice versa. Source associations request nullification of
submission/score references on destruction; persistence and lifecycle
operations must implement that behavior explicitly.

Source rules still deferred include root-account-only ownership, creator and
name/color presence checks, hex-color format, name/icon length limits, the
three-active-status limit per root account, active-icon uniqueness and
allocation, active/deleted deleting-user consistency, permissions, applicability
and final-grade-value decisions, submission status reconciliation, deletion
cleanup, EF mappings, migrations, endpoints, and UI. Built-in standard grade
statuses are a separate Canvas model and are not introduced in this batch.

## Executable MVP domain behavior

Canvas reference commit: `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`

The Domain now contains executable, framework-independent rules alongside the
structural metadata. Relevant Canvas references are [`course.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/course.rb), [`enrollment.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/enrollment.rb), [`abstract_assignment.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/abstract_assignment.rb), and [`submission.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/submission.rb).

`Course`, `Enrollment`, `AbstractAssignment`, and `Submission` expose guarded
transition operations rather than requiring callers to assign workflow states
directly. Invalid transitions return errors and leave the entity unchanged.
Assignment validation preserves Canvas grading types, nonnegative points,
required Course ownership, date ordering, and the nullable/unlimited attempt
semantics: null and `-1` are unlimited, while positive values are limits.
Submission acceptance checks explicit submit capability, ownership, published
assignment state, unlock/lock boundaries, and attempt limits before updating
attempt, state, and timestamps. Granted `Submission.ExtraAttempts` extends a
positive assignment limit; null and `-1` remain unlimited. Due dates do not by
themselves prevent a late submission; lock dates do.

`SubmissionGradingService` separates grading from posting. Grading requires an
explicit grade capability, validates the submission/assignment/course identity,
and updates current score, grade, and feedback values; posting requires an
explicit post-grades capability and copies those values into separate published
fields with `PostedAt`. Offline/on-paper and explicitly missing work may be
graded without fabricating an attempt. Regrading clears publication until the
new grade is posted; resubmission clears prior posted/current grade values and
marks `GradeMatchesCurrentSubmission` false. Feedback is published only by
copying stored feedback during `PostGrade`; a caller-supplied display string
cannot make arbitrary feedback visible. Score projections return no protected
values without a viewing capability.

`ContextModule` now has guarded publication, validation, deterministic item
ordering, prerequisite and unlock evaluation, sequential progression, and
completion evaluation from explicit `ModulePrerequisiteEvidence` and
`ModuleItemEvidence`. Module prerequisites are identified by prerequisite-module
ID, and item evidence is identified by module-item ID; `ContentId` is never a
fallback identity, so different content types may safely share a content ID.
The supported MVP completion requirement types are `must_complete`,
`min_score`, and `min_percentage`. Requirement IDs match item IDs, thresholds
and numeric evidence must be finite, and missing numeric evidence remains
incomplete. Unsupported or contradictory configuration returns validation
errors. `RequirementCount` means the number of required items that must be
complete; with sequential progression, the first unfinished required item is
accessible and later required items are locked, while optional items do not
create barriers. Historical completion evidence on later items does not move
the sequential barrier past the first unfinished required item. This is an
explicit MVP policy; Canvas's broader completion-event vocabulary and any
different count semantics remain deferred.

Deleted submissions cannot be resubmitted or expose retained published grades
through student projections. Assignment unpublishing ignores deleted and empty
placeholder submissions, but actual attempts recorded by the submission
operation block unpublishing. Course validation allows the Canvas zero
root-account sentinel, validates course dates, and checks loaded navigation
identity/root ownership only when generated navigation IDs are known. Enrollment
activation checks loaded section identity, section ownership/state, and the
concrete enrollment-role compatibility; Student and StudentView retain the
NoPermissions fallback, while staff and observer enrollments do not.

This is intentionally an in-memory domain policy: item content loading,
persistence, API authorization, and Canvas's full completion-event vocabulary
remain outside this batch.

The executable scope intentionally does not provide API/application
authorization, persistence transactions, attempt-history records, assignment
overrides, grading-period assignment, score recomputation, durable feedback
storage,
late-policy application, grading-standard conversion, workflow audit events,
EF configuration, migrations, endpoints, or UI behavior. Date-dependent rules
accept an explicit `DateTimeOffset`; application workflows should provide a
clock rather than using ambient system time.

## Application workflows

The Application layer workflows include `PublishCourseWorkflow`,
`ActivateEnrollmentWorkflow`, `SubmitAssignmentWorkWorkflow`,
`GradeSubmissionWorkflow`, and `PostGradeWorkflow`. The read-only
`GetMyPublishedGradeWorkflow` returns a dedicated projection. They accept only
resource identifiers and supported payload values, derive identity and Domain
capabilities from trusted Application boundaries, load the required related
resources through focused repository ports, call the existing Domain operations,
apply a supplied `TimeProvider` timestamp after successful mutations, and save
exactly once on success.

Assignment submission supports the existing body, URL, and submission-type
fields; the selected type must be permitted by the assignment, online text
requires a body, online URL requires a URL, and unsupported file/media types
are rejected because file storage is not part of this workflow. A new
submission is added only after `SubmissionGradingService.Submit` accepts it.
Resubmissions reuse the existing student submission and preserve Domain
attempt, availability, limit, and deleted-record rules. Grading accepts score,
grade, and feedback without posting; posting remains an explicit separate
operation. The student read workflow queries only the trusted current
student's submission and uses `GradeVisibility.GetStudentView`, so it cannot
return raw or unpublished data.

Module validation safely rejects duplicate item identities, and counted
completion does not move a sequential-access barrier past the first unfinished
required item merely because later historical evidence satisfies the count.
The Course root-account sentinel permits zero but rejects negative values.
Missing targets, missing required relations, authorization failures, and Domain
rejections return typed workflow results without saving or mutating the Domain
entity. Cancellation is passed through repository, authorization, and save
boundaries; unexpected infrastructure exceptions are not converted into
ordinary workflow failures.

The repository, persistence, trusted-user, and authorization interfaces are
Application boundaries only. Infrastructure implementations, authentication,
database loading, transactions, API endpoints, and UI integration remain
deferred.
