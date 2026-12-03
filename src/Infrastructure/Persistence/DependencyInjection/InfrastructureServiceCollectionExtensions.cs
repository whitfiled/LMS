/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 *
 * This software and its associated source code, documentation, and other
 * materials are private and proprietary property of the copyright holder.
 * No permission or license is granted to use, copy, modify, publish,
 * distribute, sublicense, sell, or create derivative works without prior
 * written permission.
 */

using Application.Workflows;
using Infrastructure.Persistence.Options;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Application.Authentication;
using Infrastructure.Security.Authentication;
using Microsoft.AspNetCore.Identity;
using Application.Preferences;
using Infrastructure.Persistence.Preferences;
using Application.Accounts;
using Infrastructure.Persistence.Repositories.Accounts;
using Infrastructure.Security.Accounts;

namespace Infrastructure.Persistence.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddLmsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<LmsPersistenceOptions>()
            .Configure(options => options.ConnectionString = configuration.GetConnectionString(LmsPersistenceOptions.ConnectionStringName) ?? string.Empty)
            .Validate(options => !string.IsNullOrWhiteSpace(options.ConnectionString), "The LMS SQL Server connection string is required.")
            .ValidateOnStart();

        services.AddDbContext<LmsDbContext>((serviceProvider, options) =>
        {
            var persistenceOptions = serviceProvider.GetRequiredService<IOptions<LmsPersistenceOptions>>().Value;

            options.UseSqlServer(persistenceOptions.ConnectionString);
        });

        services.AddHttpContextAccessor();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ITrustedCurrentUser, HttpContextCurrentUser>();
        services.AddScoped<IResourceAuthorization, LmsResourceAuthorization>();
        services.AddScoped<ILocalCredentialVerifier, LocalCredentialVerifier>();
        services.AddScoped<ILocalSessionRevoker, LocalSessionRevoker>();
        services.AddSingleton<IPasswordHasher<LocalCredential>, PasswordHasher<LocalCredential>>();
        services.AddScoped<IUserNavigationPreferenceStore, UserNavigationPreferenceStore>();
        services.AddScoped<IAccountDirectory, AccountDirectory>();
        services.AddScoped<IAccountPermissionReader, AccountPermissionReader>();
        services.AddScoped<IAccountAdministratorStore, AccountAdministratorStore>();
        services.AddScoped<IAccountCourseReader, AccountCourseReader>();

        services.AddScoped<ICourseWorkflowRepository, CourseWorkflowRepository>();
        services.AddScoped<IEnrollmentWorkflowRepository, EnrollmentWorkflowRepository>();
        services.AddScoped<ISubmissionWorkflowRepository, SubmissionWorkflowRepository>();
        services.AddScoped<IAssignmentWorkflowRepository, AssignmentWorkflowRepository>();
        services.AddScoped<IModuleWorkflowRepository, ModuleWorkflowRepository>();
        services.AddScoped<IWorkflowPersistence, WorkflowPersistence>();

        return services;
    }
}
