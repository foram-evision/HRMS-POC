namespace HRMS.Application.Common;

/// <summary>
/// Application-wide constants for roles and standard messages.
/// </summary>
public static class AppConstants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string HR = "HR";
    }

    public static class Messages
    {
        public const string UserNotFound = "User not found.";
        public const string InvalidCredentials = "Invalid email or password.";
        public const string OrganizationNotFound = "Organization not found.";
        public const string EmployeeNotFound = "Employee not found.";
        public const string Unauthorized = "You are not authorized to perform this action.";
        public const string UserAlreadyExists = "A user with this email already exists.";
        public const string OrganizationAlreadyExists = "You already belong to an organization. Cannot create another.";
        public const string InvalidToken = "Invalid or expired token.";
        public const string NoOrganization = "User does not belong to any organization.";
    }
}
