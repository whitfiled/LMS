/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddLmsApplication(this IServiceCollection services)
    {
        services.AddScoped<PublishCourseWorkflow>();
        services.AddScoped<ActivateEnrollmentWorkflow>();
        services.AddScoped<SubmitAssignmentWorkWorkflow>();
        services.AddScoped<GradeSubmissionWorkflow>();
        services.AddScoped<PostGradeWorkflow>();
        services.AddScoped<GetMyPublishedGradeWorkflow>();
        services.AddScoped<PublishAssignmentWorkflow>();
        services.AddScoped<UnpublishAssignmentWorkflow>();
        services.AddScoped<DeleteAssignmentWorkflow>();
        services.AddScoped<CompleteCourseWorkflow>();
        services.AddScoped<ReopenCourseWorkflow>();
        services.AddScoped<DeleteCourseWorkflow>();
        services.AddScoped<CompleteEnrollmentWorkflow>();
        services.AddScoped<RejectEnrollmentWorkflow>();
        services.AddScoped<DeleteEnrollmentWorkflow>();
        services.AddScoped<PublishModuleWorkflow>();
        services.AddScoped<UnpublishModuleWorkflow>();
        services.AddScoped<EvaluateModuleWorkflow>();

        return services;
    }
}
