/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Submissions;

namespace Application.Workflows;

public interface IWorkflowPersistence
{
    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task AddSubmissionAsync(Submission submission, CancellationToken cancellationToken);
}
