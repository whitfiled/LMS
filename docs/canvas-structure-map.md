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
