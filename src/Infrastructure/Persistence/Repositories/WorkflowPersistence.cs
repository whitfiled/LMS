/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Submissions;

namespace Infrastructure.Persistence.Repositories;

public sealed class WorkflowPersistence(LmsDbContext dbContext) : IWorkflowPersistence
{
    public Task AddSubmissionAsync(Submission submission, CancellationToken cancellationToken)
    {
        dbContext.Submissions.Add(submission);

        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
