/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.Grades;
using Application.Tests;
using Application.Workflows;
using Contracts.Workflows;
using Domain.Grading;
using Domain.Validation;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Api.Tests;

public sealed class GradesControllerTests
{
    [Fact]
    public async Task Unposted_grade_and_feedback_are_not_returned()
    {
        var now = DateTimeOffset.UnixEpoch;
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, now);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, new DomainActor(DomainCapability.Grade), 8, "B", "private", now).IsValid);
        var repository = new TestSubmissionRepository
        {
            GradeViewTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission),
            StudentSubmission = submission
        };
        var controller = new GradesController(new GetMyPublishedGradeWorkflow(repository, new TestCurrentUser(7), new TestAuthorization()));

        var result = Assert.IsType<OkObjectResult>(await controller.GetMyGrade(42, CancellationToken.None));
        var response = Assert.IsType<MyPublishedGradeResponse>(result.Value);

        Assert.Null(response.Score);
        Assert.Null(response.Grade);
        Assert.Null(response.Feedback);
        Assert.Equal(7, repository.RequestedStudentId);
    }
}
