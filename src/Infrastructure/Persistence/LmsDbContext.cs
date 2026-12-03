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

using Infrastructure.Persistence.Configuration;
using Domain.Accounts;
using Domain.Assignments;
using Domain.Assessments;
using Domain.Authentication;
using Domain.Communication;
using Domain.Courses;
using Domain.Content;
using Domain.Discussions;
using Domain.Enrollments;
using Domain.Files;
using Domain.Groups;
using Domain.Grading;
using Domain.Roles;
using Domain.Terms;
using Domain.Users;
using Domain.Notifications;
using Domain.Submissions;
using Domain.Quizzes;
using Domain.Rubrics;
using Domain.Outcomes;
using Domain.Pages;
using Domain.Modules;
using Domain.Permissions;
using Infrastructure.Security.Authentication;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class LmsDbContext(DbContextOptions<LmsDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<AccountUser> AccountUsers => Set<AccountUser>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<AssignmentGroup> AssignmentGroups => Set<AssignmentGroup>();
    public DbSet<AuthenticationProvider> AuthenticationProviders => Set<AuthenticationProvider>();
    public DbSet<CommunicationChannel> CommunicationChannels => Set<CommunicationChannel>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseSection> CourseSections => Set<CourseSection>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<EnrollmentTerm> EnrollmentTerms => Set<EnrollmentTerm>();
    public DbSet<Folder> Folders => Set<Folder>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupCategory> GroupCategories => Set<GroupCategory>();
    public DbSet<GroupMembership> GroupMemberships => Set<GroupMembership>();
    public DbSet<GradingStandard> GradingStandards => Set<GradingStandard>();
    public DbSet<PostPolicy> PostPolicies => Set<PostPolicy>();
    public DbSet<LatePolicy> LatePolicies => Set<LatePolicy>();
    public DbSet<GradingPeriodGroup> GradingPeriodGroups => Set<GradingPeriodGroup>();
    public DbSet<GradingPeriod> GradingPeriods => Set<GradingPeriod>();
    public DbSet<Score> Scores => Set<Score>();
    public DbSet<ScoreMetadata> ScoreMetadata => Set<ScoreMetadata>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<CustomGradeStatus> CustomGradeStatuses => Set<CustomGradeStatus>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizGroup> QuizGroups => Set<QuizGroup>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizSubmission> QuizSubmissions => Set<QuizSubmission>();
    public DbSet<QuizSubmissionEvent> QuizSubmissionEvents => Set<QuizSubmissionEvent>();
    public DbSet<AssessmentQuestionBank> AssessmentQuestionBanks => Set<AssessmentQuestionBank>();
    public DbSet<AssessmentQuestion> AssessmentQuestions => Set<AssessmentQuestion>();
    public DbSet<AssessmentQuestionBankUser> AssessmentQuestionBankUsers => Set<AssessmentQuestionBankUser>();
    public DbSet<Rubric> Rubrics => Set<Rubric>();
    public DbSet<RubricAssociation> RubricAssociations => Set<RubricAssociation>();
    public DbSet<RubricAssessment> RubricAssessments => Set<RubricAssessment>();
    public DbSet<RubricCriterion> RubricCriteria => Set<RubricCriterion>();
    public DbSet<ContentTag> ContentTags => Set<ContentTag>();
    public DbSet<LearningOutcome> LearningOutcomes => Set<LearningOutcome>();
    public DbSet<LearningOutcomeGroup> LearningOutcomeGroups => Set<LearningOutcomeGroup>();
    public DbSet<LearningOutcomeResult> LearningOutcomeResults => Set<LearningOutcomeResult>();
    public DbSet<LearningOutcomeQuestionResult> LearningOutcomeQuestionResults => Set<LearningOutcomeQuestionResult>();
    public DbSet<DiscussionTopic> DiscussionTopics => Set<DiscussionTopic>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<DiscussionEntry> DiscussionEntries => Set<DiscussionEntry>();
    public DbSet<Wiki> Wikis => Set<Wiki>();
    public DbSet<WikiPage> WikiPages => Set<WikiPage>();
    public DbSet<ContextModule> ContextModules => Set<ContextModule>();
    public DbSet<ContextModuleProgression> ContextModuleProgressions => Set<ContextModuleProgression>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPolicy> NotificationPolicies => Set<NotificationPolicy>();
    public DbSet<Pseudonym> Pseudonyms => Set<Pseudonym>();
    public DbSet<LocalCredential> LocalCredentials => Set<LocalCredential>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RoleOverride> RoleOverrides => Set<RoleOverride>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        LmsDbContextModelConfiguration.Apply(modelBuilder);
    }
}
