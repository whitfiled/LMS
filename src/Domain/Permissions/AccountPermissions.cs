/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Domain.Permissions;

public static class AccountPermissions
{
    public const string ManageAccountMemberships = "manage_account_memberships";
    public const string ManageAccountSettings = "manage_account_settings";
    public const string ManageRoleOverrides = "manage_role_overrides";
    public const string ReadCourseList = "read_course_list";

    public static bool IsSupported(string permission) => permission is
        ManageAccountMemberships or ManageAccountSettings or ManageRoleOverrides or ReadCourseList;
}
