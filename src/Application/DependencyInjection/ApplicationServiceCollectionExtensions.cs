/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Application.Authentication;
using Application.Preferences;
using Application.Accounts;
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
        services.AddScoped<SignInWorkflow>();
        services.AddScoped<GetNavigationPreferenceWorkflow>();
        services.AddScoped<UpdateNavigationPreferenceWorkflow>();
        services.AddScoped<ListAccountsWorkflow>();
        services.AddScoped<GetAccountWorkflow>();
        services.AddScoped<AssignAccountAdministratorWorkflow>();
        services.AddScoped<ListAccountCoursesWorkflow>();

        return services;
    }
}
