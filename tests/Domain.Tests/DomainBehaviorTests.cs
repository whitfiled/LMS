using Domain.Assignments;
using Domain.Courses;
using Domain.Enrollments;
using Domain.Grading;
using Domain.Modules;
using Domain.Roles;
using Domain.Submissions;
using Domain.Validation;
using Xunit;

namespace Domain.Tests;

public class DomainBehaviorTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Course_publish_and_complete_follow_guarded_transitions()
    {
        var course = ValidCourse();

        Assert.False(course.TryComplete(out _));
        Assert.Equal(CourseState.Created, course.WorkflowState);
        Assert.True(course.TryPublish(out _));
        Assert.Equal(CourseState.Available, course.WorkflowState);
        Assert.True(course.TryComplete(out _));
        Assert.Equal(CourseState.Completed, course.WorkflowState);
    }

    [Fact]
    public void Assignment_cannot_publish_from_an_invalid_state()
    {
        var assignment = ValidAssignment();

        Assert.False(assignment.TryPublish(out _));
        Assert.Equal(AssignmentWorkflowState.Published, assignment.WorkflowState);
        Assert.True(assignment.TryUnpublish(out _));
        Assert.Equal(AssignmentWorkflowState.Unpublished, assignment.WorkflowState);
        Assert.True(assignment.TryPublish(out _));
    }

    [Fact]
    public void Submission_rejects_before_unlock_without_mutating_attempt()
    {
        var assignment = ValidAssignment();
        assignment.UnlockAt = Now.AddMinutes(1);
        var submission = ValidSubmission(assignment);
        var before = (submission.Attempt, submission.WorkflowState, submission.SubmittedAt, submission.UpdatedAt);

        var result = SubmissionGradingService.Submit(submission, assignment, Submitter(), Now);

        Assert.False(result.IsValid);
        Assert.Contains("not yet available", result.Errors.Single(error => error.Contains("not yet available")));
        Assert.Equal(before.Attempt, submission.Attempt);
        Assert.Equal(before.WorkflowState, submission.WorkflowState);
        Assert.Equal(before.SubmittedAt, submission.SubmittedAt);
        Assert.Equal(before.UpdatedAt, submission.UpdatedAt);
        Assert.Equal(SubmissionWorkflowState.Unsubmitted, submission.WorkflowState);
        Assert.Null(submission.SubmittedAt);
    }

    [Fact]
    public void Submission_accepts_at_unlock_and_enforces_positive_attempt_limit()
    {
        var assignment = ValidAssignment();
        assignment.UnlockAt = Now;
        assignment.AllowedAttempts = 2;
        var submission = ValidSubmission(assignment);

        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.Equal(1, submission.Attempt);
        Assert.Equal(Now, submission.SubmittedAt);

        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now.AddMinutes(1)).IsValid);
        Assert.Equal(2, submission.Attempt);

        var rejected = SubmissionGradingService.Submit(submission, assignment, Submitter(), Now.AddMinutes(2));
        Assert.False(rejected.IsValid);
        Assert.Equal(2, submission.Attempt);
        Assert.Equal(Now.AddMinutes(1), submission.SubmittedAt);
    }

    [Fact]
    public void Null_and_negative_one_attempt_limits_are_unlimited()
    {
        foreach (var allowedAttempts in new int?[] { null, -1 })
        {
            var assignment = ValidAssignment();
            assignment.AllowedAttempts = allowedAttempts;
            var submission = ValidSubmission(assignment);

            for (var attempt = 0; attempt < 3; attempt++)
            {
                Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now.AddMinutes(attempt)).IsValid);
            }

            Assert.Equal(3, submission.Attempt);
        }
    }

    [Fact]
    public void Unauthorized_grade_and_post_operations_do_not_mutate_submission()
    {
        var assignment = ValidAssignment();
        var submission = ValidSubmission(assignment);
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);

        var gradeResult = SubmissionGradingService.Grade(submission, assignment, Submitter(), 8, "B", Now);
        Assert.False(gradeResult.IsValid);
        Assert.Null(submission.Score);
        Assert.Null(submission.Grade);
        Assert.Equal(SubmissionWorkflowState.Submitted, submission.WorkflowState);

        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 8, "B", Now).IsValid);
        var postResult = SubmissionGradingService.PostGrade(submission, Grader(), Now.AddMinutes(1));
        Assert.False(postResult.IsValid);
        Assert.Null(submission.PostedAt);
    }

    [Fact]
    public void Student_view_hides_unpublished_grade_and_feedback()
    {
        var assignment = ValidAssignment();
        var submission = ValidSubmission(assignment);
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 8, "B", "private feedback", Now).IsValid);

        var hidden = GradeVisibility.GetStudentView(submission, Student());
        Assert.Null(hidden.Score);
        Assert.Null(hidden.Grade);
        Assert.Null(hidden.Feedback);
        Assert.False(hidden.IsPublished);

        Assert.True(SubmissionGradingService.PostGrade(submission, GraderAndPoster(), Now.AddMinutes(1)).IsValid);
        var visible = GradeVisibility.GetStudentView(submission, Student());
        Assert.Equal(8, visible.Score);
        Assert.Equal("B", visible.Grade);
        Assert.Equal("private feedback", visible.Feedback);
        Assert.True(visible.IsPublished);
    }

    [Fact]
    public void Enrollment_completion_is_guarded_and_rejected_transition_does_not_mutate()
    {
        var enrollment = new StudentEnrollment
        {
            UserId = 1,
            CourseId = 1,
            CourseSectionId = 1,
            RootAccountId = 1,
            RoleId = 1,
            Role = new Role { BaseRoleType = RoleBaseType.StudentEnrollment }
        };

        Assert.True(enrollment.TryActivate(out _));
        Assert.Equal(EnrollmentWorkflowState.Active, enrollment.WorkflowState);
        Assert.True(enrollment.TryComplete(Now, out _));
        Assert.Equal(EnrollmentWorkflowState.Completed, enrollment.WorkflowState);
        Assert.Equal(Now, enrollment.CompletedAt);

        Assert.False(enrollment.TryActivate(out _));
        Assert.Equal(EnrollmentWorkflowState.Completed, enrollment.WorkflowState);
        Assert.Equal(Now, enrollment.CompletedAt);
    }

    [Fact]
    public void Submission_at_lock_boundary_is_rejected_without_mutation()
    {
        var assignment = ValidAssignment();
        assignment.LockAt = Now;
        var submission = ValidSubmission(assignment);

        var result = SubmissionGradingService.Submit(submission, assignment, Submitter(), Now);

        Assert.False(result.IsValid);
        Assert.Equal(SubmissionWorkflowState.Unsubmitted, submission.WorkflowState);
        Assert.Null(submission.Attempt);
        Assert.Null(submission.SubmittedAt);
    }

    [Fact]
    public void Score_view_keeps_posted_and_unposted_values_distinct()
    {
        var score = new Score
        {
            CurrentScore = 70,
            FinalScore = 72,
            CurrentPoints = 70,
            FinalPoints = 72,
            UnpostedCurrentScore = 85,
            UnpostedFinalScore = 87,
            UnpostedCurrentPoints = 85,
            UnpostedFinalPoints = 87
        };

        var student = GradeVisibility.GetScoreView(score, Student(), true);
        var instructor = GradeVisibility.GetScoreView(score, new DomainActor(DomainCapability.ViewUnpublishedGrades), false);

        Assert.Equal(70, student.CurrentScore);
        Assert.Equal(72, student.FinalScore);
        Assert.False(student.IncludesUnposted);
        Assert.Equal(85, instructor.CurrentScore);
        Assert.Equal(87, instructor.FinalScore);
        Assert.True(instructor.IncludesUnposted);
    }

    [Fact]
    public void Score_view_with_no_capability_returns_no_values()
    {
        var score = new Score { CurrentScore = 70, FinalScore = 72, UnpostedCurrentScore = 85, UnpostedFinalScore = 87 };

        var result = GradeVisibility.GetScoreView(score, new DomainActor(DomainCapability.None), false);

        Assert.Null(result.CurrentScore);
        Assert.Null(result.FinalScore);
        Assert.Null(result.CurrentPoints);
        Assert.Null(result.FinalPoints);
    }

    [Fact]
    public void Extra_attempts_extend_a_bounded_assignment()
    {
        var assignment = ValidAssignment();
        assignment.AllowedAttempts = 1;
        var submission = ValidSubmission(assignment);
        submission.ExtraAttempts = 1;

        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now.AddMinutes(1)).IsValid);
        Assert.Equal(2, submission.Attempt);
    }

    [Fact]
    public void Grading_rejects_cross_assignment_without_mutating_submission()
    {
        var first = ValidAssignment();
        var second = ValidAssignment();
        var submission = ValidSubmission(first);
        Assert.True(SubmissionGradingService.Submit(submission, first, Submitter(), Now).IsValid);
        var before = (submission.Score, submission.Grade, submission.WorkflowState, submission.GradedAt);

        var result = SubmissionGradingService.Grade(submission, second, Grader(), 8, "B", Now);

        Assert.False(result.IsValid);
        Assert.Equal(before, (submission.Score, submission.Grade, submission.WorkflowState, submission.GradedAt));
    }

    [Fact]
    public void New_course_validates_before_database_identity_exists_and_invalid_publish_is_atomic()
    {
        var course = ValidCourse();
        Assert.True(course.Validate().IsValid);
        course.Name = string.Empty;
        var before = course.WorkflowState;

        Assert.False(course.TryPublish(out _));
        Assert.Equal(before, course.WorkflowState);
    }

    [Fact]
    public void Offline_and_missing_work_can_be_graded_without_an_attempt()
    {
        var assignment = ValidAssignment();
        assignment.SubmissionTypes = "on_paper";
        var submission = ValidSubmission(assignment);
        submission.SubmissionType = "missing";

        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 0, "F", Now).IsValid);
        Assert.Null(submission.Attempt);
        Assert.Equal(SubmissionWorkflowState.Graded, submission.WorkflowState);
    }

    [Fact]
    public void Due_date_must_remain_inside_availability_bounds()
    {
        var assignment = ValidAssignment();
        assignment.UnlockAt = Now;
        assignment.DueAt = Now.AddMinutes(-1);

        Assert.False(assignment.Validate().IsValid);
    }

    [Fact]
    public void Assignment_with_student_work_cannot_be_unpublished()
    {
        var assignment = ValidAssignment();
        var submission = ValidSubmission(assignment);
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        assignment.Submissions.Add(submission);
        var before = assignment.WorkflowState;

        Assert.False(assignment.TryUnpublish(out _));
        Assert.Equal(before, assignment.WorkflowState);
    }

    [Fact]
    public void Regrade_and_resubmission_make_new_values_unpublished()
    {
        var assignment = ValidAssignment();
        var submission = ValidSubmission(assignment);
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 8, "B", "old", Now).IsValid);
        Assert.True(SubmissionGradingService.PostGrade(submission, GraderAndPoster(), Now.AddMinutes(1)).IsValid);
        Assert.True(GradeVisibility.GetStudentView(submission, Student()).IsPublished);

        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 9, "A", "new", Now.AddMinutes(2)).IsValid);
        Assert.False(GradeVisibility.GetStudentView(submission, Student()).IsPublished);
        Assert.False(submission.GradeMatchesCurrentSubmission == true);

        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now.AddMinutes(3)).IsValid);
        Assert.Null(submission.PostedAt);
        Assert.Null(submission.PublishedGrade);
        Assert.False(submission.GradeMatchesCurrentSubmission == true);
    }

    [Fact]
    public void Modules_require_prerequisites_and_sequential_completion()
    {
        var module = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Week 1", RequireSequentialProgress = true };
        module.TryUnpublish(out _);
        module.TryPublish(out _);
        module.Prerequisites.Add(new ModulePrerequisite(1, 20, "Intro"));
        module.Items.Add(new ModuleItem(1, "page", 1));
        module.Items.Add(new ModuleItem(2, "page", 2));

        var locked = ModuleBehavior.Evaluate(module, [], [], Now);
        Assert.False(locked.IsUnlocked);
        var first = ModuleBehavior.Evaluate(module, [new ModulePrerequisiteEvidence(20, true)], [new ModuleItemEvidence(1, true)], Now);
        Assert.True(first.IsUnlocked);
        Assert.False(first.IsComplete);
        Assert.Contains(2, first.AccessibleItemIds);
        Assert.Empty(first.LockedItemIds);
    }

    [Fact]
    public void Duplicate_module_item_ids_return_validation_errors_without_throwing()
    {
        var module = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Duplicate items" };
        module.Items.Add(new ModuleItem(1, "page"));
        module.Items.Add(new ModuleItem(1, "assignment"));
        module.CompletionRequirements.Add(new ModuleCompletionRequirement(1, "must_complete"));

        var result = ModuleBehavior.Validate(module);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("item ids"));
    }

    [Fact]
    public void Negative_course_root_account_ids_are_rejected()
    {
        var course = ValidCourse();
        course.RootAccountId = -1;

        Assert.False(course.Validate().IsValid);
    }

    [Fact]
    public void Counted_sequential_completion_does_not_bypass_the_first_unfinished_item()
    {
        var module = new ContextModule(10)
        {
            ContextId = 1,
            ContextType = "Course",
            Name = "Counted sequential",
            RequireSequentialProgress = true,
            RequirementCount = 1
        };
        module.Items.Add(new ModuleItem(1, "page"));
        module.Items.Add(new ModuleItem(2, "page"));

        var result = ModuleBehavior.Evaluate(module, [], [new ModuleItemEvidence(2, true)], Now);

        Assert.True(result.IsComplete);
        Assert.Contains(1, result.AccessibleItemIds);
        Assert.Contains(2, result.LockedItemIds);
    }

    [Fact]
    public void Module_numeric_requirements_use_item_identity_and_boundaries()
    {
        var module = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Scores" };
        module.Items.Add(new ModuleItem(1, "page") { CompletionRequired = true, ContentId = 5 });
        module.Items.Add(new ModuleItem(2, "assignment") { CompletionRequired = true, ContentId = 5 });
        module.CompletionRequirements.Add(new ModuleCompletionRequirement(1, "min_score") { MinScore = 80 });
        module.CompletionRequirements.Add(new ModuleCompletionRequirement(2, "min_percentage") { MinPercentage = 0.8 });

        var below = ModuleBehavior.Evaluate(module, [], [new ModuleItemEvidence(1, true, 79), new ModuleItemEvidence(2, true, Percentage: 0.8)], Now);
        var at = ModuleBehavior.Evaluate(module, [], [new ModuleItemEvidence(1, true, 80), new ModuleItemEvidence(2, true, Percentage: 0.8)], Now);
        var above = ModuleBehavior.Evaluate(module, [], [new ModuleItemEvidence(1, true, 81), new ModuleItemEvidence(2, true, Percentage: 0.81)], Now);

        Assert.False(below.IsComplete);
        Assert.True(at.IsComplete);
        Assert.True(above.IsComplete);
    }

    [Fact]
    public void Module_missing_and_nonfinite_numeric_evidence_does_not_complete()
    {
        var module = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Scores" };
        module.Items.Add(new ModuleItem(1, "assignment") { CompletionRequired = true });
        module.CompletionRequirements.Add(new ModuleCompletionRequirement(1, "min_score") { MinScore = 80 });

        var missing = ModuleBehavior.Evaluate(module, [], [], Now);
        var nonfinite = ModuleBehavior.Evaluate(module, [], [new ModuleItemEvidence(1, true, double.NaN)], Now);

        Assert.False(missing.IsComplete);
        Assert.Contains("finite", nonfinite.Errors.Single());
    }

    [Fact]
    public void Module_requirement_count_and_configuration_are_explicit()
    {
        var counted = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Counted", RequirementCount = 1 };
        counted.Items.Add(new ModuleItem(1, "page"));
        counted.Items.Add(new ModuleItem(2, "page"));
        var complete = ModuleBehavior.Evaluate(counted, [], [new ModuleItemEvidence(1, true)], Now);
        Assert.True(complete.IsComplete);

        var invalid = new ContextModule(11) { ContextId = 1, ContextType = "Course", Name = "Invalid" };
        invalid.Items.Add(new ModuleItem(1, "page"));
        invalid.CompletionRequirements.Add(new ModuleCompletionRequirement(1, "other") { MinScore = 10 });
        var invalidResult = ModuleBehavior.Evaluate(invalid, [], [], Now);
        Assert.Contains(invalidResult.Errors, error => error.Contains("unsupported"));
    }

    [Fact]
    public void Module_duplicate_and_invalid_identity_evidence_is_rejected_without_mutation()
    {
        var module = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Identity" };
        module.Prerequisites.Add(new ModulePrerequisite(1, 20, "Same"));
        module.Prerequisites.Add(new ModulePrerequisite(2, 21, "Same"));
        module.Items.Add(new ModuleItem(1, "page") { ContentId = 5 });

        var result = ModuleBehavior.Evaluate(
            module,
            [new ModulePrerequisiteEvidence(20, true), new ModulePrerequisiteEvidence(20, true)],
            [new ModuleItemEvidence(1, true), new ModuleItemEvidence(0, true)],
            Now);

        Assert.False(result.IsUnlocked);
        Assert.Contains(result.Errors, error => error.Contains("duplicate"));
        Assert.Equal(ContextModuleWorkflowState.Active, module.WorkflowState);
    }

    [Fact]
    public void Module_access_distinguishes_sequential_nonsequential_optional_and_global_locking()
    {
        var sequential = new ContextModule(10) { ContextId = 1, ContextType = "Course", Name = "Sequential", RequireSequentialProgress = true };
        sequential.Items.Add(new ModuleItem(1, "page") { CompletionRequired = true });
        sequential.Items.Add(new ModuleItem(2, "page") { CompletionRequired = true });
        var sequentialResult = ModuleBehavior.Evaluate(sequential, [], [], Now);
        Assert.Equal([1L], sequentialResult.AccessibleItemIds);
        Assert.Equal([2L], sequentialResult.LockedItemIds);

        var nonsequential = new ContextModule(11) { ContextId = 1, ContextType = "Course", Name = "Open" };
        nonsequential.Items.Add(new ModuleItem(1, "page") { CompletionRequired = true });
        nonsequential.Items.Add(new ModuleItem(2, "page") { CompletionRequired = true });
        var openResult = ModuleBehavior.Evaluate(nonsequential, [], [], Now);
        Assert.Equal([1L, 2L], openResult.AccessibleItemIds);
        Assert.Empty(openResult.LockedItemIds);

        var optional = new ContextModule(12) { ContextId = 1, ContextType = "Course", Name = "Optional", RequireSequentialProgress = true };
        optional.Items.Add(new ModuleItem(1, "page") { CompletionRequired = true });
        optional.Items.Add(new ModuleItem(2, "page") { CompletionRequired = false });
        var optionalResult = ModuleBehavior.Evaluate(optional, [], [], Now);
        Assert.Equal([1L, 2L], optionalResult.AccessibleItemIds);

        var unpublished = new ContextModule(13) { ContextId = 1, ContextType = "Course", Name = "Locked" };
        unpublished.TryUnpublish(out _);
        unpublished.Items.Add(new ModuleItem(1, "page"));
        var lockedResult = ModuleBehavior.Evaluate(unpublished, [], [new ModuleItemEvidence(1, true)], Now);
        Assert.Equal([1L], lockedResult.LockedItemIds);
    }

    [Fact]
    public void Deleted_submission_cannot_resubmit_and_hides_retained_publication()
    {
        var assignment = ValidAssignment();
        var submission = ValidSubmission(assignment);
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 8, "B", "feedback", Now).IsValid);
        Assert.True(SubmissionGradingService.PostGrade(submission, GraderAndPoster(), Now).IsValid);
        Assert.True(submission.TryDelete(Now.AddMinutes(1), out _));
        var before = (submission.Attempt, submission.WorkflowState, submission.PostedAt, submission.PublishedGrade, submission.PublishedFeedback);

        Assert.False(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now.AddMinutes(2)).IsValid);
        Assert.Equal(before, (submission.Attempt, submission.WorkflowState, submission.PostedAt, submission.PublishedGrade, submission.PublishedFeedback));
        Assert.False(GradeVisibility.GetStudentView(submission, Student()).IsPublished);
    }

    [Fact]
    public void Grading_rejects_nonfinite_values_but_preserves_finite_negative_and_extra_credit()
    {
        var assignment = ValidAssignment();
        var submission = ValidSubmission(assignment);
        Assert.False(SubmissionGradingService.Grade(submission, assignment, Grader(), double.NaN, "A", Now).IsValid);
        assignment.PointsPossible = double.PositiveInfinity;
        Assert.False(assignment.Validate().IsValid);
        assignment.PointsPossible = 10;
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), -1, "A", Now).IsValid);
        Assert.Equal(-1, submission.Score);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 15, "A", Now).IsValid);
        Assert.Equal(15, submission.Score);
        submission.Score = double.NegativeInfinity;
        Assert.False(SubmissionGradingService.PostGrade(submission, GraderAndPoster(), Now).IsValid);
        Assert.Null(submission.PostedAt);
    }

    [Fact]
    public void Enrollment_role_and_section_invariants_guard_activation()
    {
        var roles = new (Enrollment Enrollment, RoleBaseType RoleType, long? AssociatedUserId)[]
        {
            (new StudentEnrollment(), RoleBaseType.StudentEnrollment, null),
            (new StudentViewEnrollment(), RoleBaseType.StudentEnrollment, null),
            (new TeacherEnrollment(), RoleBaseType.TeacherEnrollment, null),
            (new TaEnrollment(), RoleBaseType.TaEnrollment, null),
            (new DesignerEnrollment(), RoleBaseType.DesignerEnrollment, null),
            (new ObserverEnrollment(), RoleBaseType.ObserverEnrollment, 2)
        };
        foreach (var (enrollment, roleType, associatedUserId) in roles)
        {
            enrollment.UserId = 1;
            enrollment.CourseId = 1;
            enrollment.CourseSectionId = 1;
            enrollment.RootAccountId = 1;
            enrollment.RoleId = 1;
            enrollment.Role = new Role { BaseRoleType = roleType };
            enrollment.AssociatedUserId = associatedUserId;
            enrollment.CourseSection = new CourseSection { CourseId = 1, RootAccountId = 1 };
            Assert.True(enrollment.TryActivate(out _), enrollment.GetType().Name);
        }

        var deletedSection = new CourseSection { CourseId = 1, RootAccountId = 1, WorkflowState = CourseSectionState.Deleted };
        var rejected = new StudentEnrollment { UserId = 1, CourseId = 1, CourseSectionId = 1, RootAccountId = 1, RoleId = 1, Role = new Role { BaseRoleType = RoleBaseType.StudentEnrollment }, CourseSection = deletedSection };
        Assert.False(rejected.TryActivate(out _));
        Assert.Equal(EnrollmentWorkflowState.Invited, rejected.WorkflowState);
    }

    [Fact]
    public void Course_dates_and_loaded_ownership_are_validated()
    {
        var course = ValidCourse();
        course.StartAt = Now.AddHours(2);
        course.ConcludeAt = Now;
        Assert.False(course.Validate().IsValid);
        Assert.False(course.TryPublish(out _));
        Assert.Equal(CourseState.Created, course.WorkflowState);

        course.StartAt = null;
        course.ConcludeAt = null;
        course.Account = new Domain.Accounts.Account { RootAccountId = 9 };
        Assert.False(course.Validate().IsValid);
    }

    private static Course ValidCourse() => new()
    {
        AccountId = 2,
        RootAccountId = 2,
        EnrollmentTermId = 3,
        Name = "Course",
        CourseCode = "COURSE",
        Uuid = "course-1"
    };

    private static Assignment ValidAssignment() => new()
    {
        ContextId = 1,
        ContextType = "Course",
        Title = "Assignment",
        GradingType = "points",
        PointsPossible = 10
    };

    private static Submission ValidSubmission(AbstractAssignment assignment) => new()
    {
        AssignmentId = 1,
        CourseId = 1,
        UserId = 1,
        Assignment = assignment
    };

    private static DomainActor Submitter() => new(DomainCapability.Submit);
    private static DomainActor Grader() => new(DomainCapability.Grade);
    private static DomainActor GraderAndPoster() => new(DomainCapability.Grade | DomainCapability.PostGrades);
    private static DomainActor Student() => new(DomainCapability.ViewPublishedGrades);
}
