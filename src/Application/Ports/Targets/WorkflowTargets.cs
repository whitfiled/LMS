/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Assignments;
using Domain.Courses;
using Domain.Submissions;

namespace Application.Workflows;

public sealed record AssignmentSubmissionTarget(AbstractAssignment Assignment, Course Course, Submission? Submission);

public sealed record SubmissionWorkflowTarget(Submission Submission, AbstractAssignment Assignment, Course Course);
