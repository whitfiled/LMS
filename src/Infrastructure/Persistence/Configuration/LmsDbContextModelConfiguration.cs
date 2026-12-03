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

using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Configuration.Authentication;
using Infrastructure.Persistence.Preferences;
using Infrastructure.Persistence.Configuration.Permissions;

namespace Infrastructure.Persistence.Configuration;

internal static class LmsDbContextModelConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        CoreEntityConfiguration.Apply(modelBuilder);
        IdentityCommunicationConfiguration.Apply(modelBuilder);
        LocalCredentialConfiguration.Apply(modelBuilder);
        UserNavigationPreferenceConfiguration.Apply(modelBuilder);
        RoleOverrideConfiguration.Apply(modelBuilder);
        AssignmentConfiguration.Apply(modelBuilder);
        FileConfiguration.Apply(modelBuilder);
        GroupConfiguration.Apply(modelBuilder);
        GradingPolicyConfiguration.Apply(modelBuilder);
        GradingPeriodConfiguration.Apply(modelBuilder);
        SubmissionConfiguration.Apply(modelBuilder);
        QuizConfiguration.Apply(modelBuilder);
        AssessmentConfiguration.Apply(modelBuilder);
        RubricConfiguration.Apply(modelBuilder);
        OutcomeConfiguration.Apply(modelBuilder);
        DiscussionConfiguration.Apply(modelBuilder);
        WikiConfiguration.Apply(modelBuilder);
        ModuleConfiguration.Apply(modelBuilder);
    }
}
