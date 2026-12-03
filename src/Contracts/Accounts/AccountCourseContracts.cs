/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Contracts.Accounts;

public sealed record AccountCourseSummary(long Id, string Name, string CourseCode);

public sealed record AccountCoursePage(IReadOnlyList<AccountCourseSummary> Courses, long? NextAfterId);
