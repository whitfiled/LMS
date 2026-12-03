/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.DependencyInjection;
using Application.Workflows;
using Application.Authentication;
using Application.Preferences;
using Application.Accounts;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Application.Tests;

public sealed class ApplicationServiceCollectionExtensionsTests
{
    [Fact]
    public void RegistersEveryApplicationWorkflowAsScoped()
    {
        var services = new ServiceCollection()
            .AddLmsApplication()
            .AddSingleton<TimeProvider>(TimeProvider.System)
            .AddSingleton<ICourseWorkflowRepository>(new TestCourseRepository(null))
            .AddSingleton<IEnrollmentWorkflowRepository>(new TestEnrollmentRepository(null))
            .AddSingleton<IAssignmentWorkflowRepository>(new TestAssignmentWorkflowRepository(null))
            .AddSingleton<IModuleWorkflowRepository>(new TestModuleWorkflowRepository(null))
            .AddSingleton<ILocalCredentialVerifier>(new TestCredentialVerifier())
            .AddSingleton<IUserNavigationPreferenceStore>(new TestNavigationPreferenceStore())
            .AddSingleton<IAccountDirectory>(new TestAccountDirectory())
            .AddSingleton<IAccountAdministratorStore>(new TestAccountAdministratorStore())
            .AddSingleton<IAccountCourseReader>(new TestAccountCourseReader())
            .AddSingleton<ISubmissionWorkflowRepository>(new TestSubmissionRepository())
            .AddSingleton<IWorkflowPersistence>(new TestPersistence())
            .AddSingleton<ITrustedCurrentUser>(new TestCurrentUser(null))
            .AddSingleton<IResourceAuthorization>(new TestAuthorization())
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });

        using var scope = services.CreateScope();

        Assert.IsType<PublishCourseWorkflow>(scope.ServiceProvider.GetRequiredService<PublishCourseWorkflow>());
        Assert.IsType<ActivateEnrollmentWorkflow>(scope.ServiceProvider.GetRequiredService<ActivateEnrollmentWorkflow>());
        Assert.IsType<SubmitAssignmentWorkWorkflow>(scope.ServiceProvider.GetRequiredService<SubmitAssignmentWorkWorkflow>());
        Assert.IsType<GradeSubmissionWorkflow>(scope.ServiceProvider.GetRequiredService<GradeSubmissionWorkflow>());
        Assert.IsType<PostGradeWorkflow>(scope.ServiceProvider.GetRequiredService<PostGradeWorkflow>());
        Assert.IsType<GetMyPublishedGradeWorkflow>(scope.ServiceProvider.GetRequiredService<GetMyPublishedGradeWorkflow>());
    }
}
