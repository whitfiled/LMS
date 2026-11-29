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
        var before = submission;

        var result = SubmissionGradingService.Submit(submission, assignment, Submitter(), Now);

        Assert.False(result.IsValid);
        Assert.Contains("not yet available", result.Errors.Single(error => error.Contains("not yet available")));
        Assert.Equal(before.Attempt, submission.Attempt);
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
        assignment.Submissions.Add(ValidSubmission(assignment));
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
        var module = new ContextModule { ContextId = 1, ContextType = "Course", Name = "Week 1", RequireSequentialProgress = true };
        module.TryUnpublish(out _);
        module.TryPublish(out _);
        module.Prerequisites.Add(new ModulePrerequisite { Name = "Intro" });
        module.Items.Add(new ModuleItem { ContentId = 1, ContentType = "page", Position = 1 });
        module.Items.Add(new ModuleItem { ContentId = 2, ContentType = "page", Position = 2 });

        var locked = ModuleBehavior.Evaluate(module, [], [], Now);
        Assert.False(locked.IsUnlocked);
        var first = ModuleBehavior.Evaluate(module, [new ModulePrerequisiteEvidence("Intro", true)], [new ModuleItemEvidence(1, true)], Now);
        Assert.True(first.IsUnlocked);
        Assert.False(first.IsComplete);
        Assert.Contains(2, first.LockedItemIds);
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
