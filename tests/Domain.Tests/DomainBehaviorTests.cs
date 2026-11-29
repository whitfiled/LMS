using Domain.Assignments;
using Domain.Courses;
using Domain.Enrollments;
using Domain.Grading;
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
        var submission = ValidSubmission();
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
        var submission = ValidSubmission();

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
            var submission = ValidSubmission();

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
        var submission = ValidSubmission();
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
        var submission = ValidSubmission();
        Assert.True(SubmissionGradingService.Submit(submission, assignment, Submitter(), Now).IsValid);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, Grader(), 8, "B", Now).IsValid);

        var hidden = GradeVisibility.GetStudentView(submission, Student(), "private feedback");
        Assert.Null(hidden.Score);
        Assert.Null(hidden.Grade);
        Assert.Null(hidden.Feedback);
        Assert.False(hidden.IsPublished);

        Assert.True(SubmissionGradingService.PostGrade(submission, GraderAndPoster(), Now.AddMinutes(1)).IsValid);
        var visible = GradeVisibility.GetStudentView(submission, Student(), "published feedback");
        Assert.Equal(8, visible.Score);
        Assert.Equal("B", visible.Grade);
        Assert.Equal("published feedback", visible.Feedback);
        Assert.True(visible.IsPublished);
    }

    [Fact]
    public void Enrollment_completion_is_guarded_and_rejected_transition_does_not_mutate()
    {
        var enrollment = new StudentEnrollment();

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
        var submission = ValidSubmission();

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

    private static Submission ValidSubmission() => new()
    {
        AssignmentId = 1,
        CourseId = 1,
        UserId = 1
    };

    private static DomainActor Submitter() => new(DomainCapability.Submit);
    private static DomainActor Grader() => new(DomainCapability.Grade);
    private static DomainActor GraderAndPoster() => new(DomainCapability.Grade | DomainCapability.PostGrades);
    private static DomainActor Student() => new(DomainCapability.ViewPublishedGrades);
}
