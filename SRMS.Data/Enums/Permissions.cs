namespace SRMS.Data.Enums
{
    public enum Permissions
    {
        None = 0,


        // Role Management

        ROLE_VIEW = 1,
        ROLE_CREATE = 2,
        ROLE_EDIT = 3,
        ROLE_DELETE = 4,
        ROLE_PERMISSION_MANAGE = 5,
        ROLE_PERMISSION_UPDATE = 6,


        // Department Employee
        DEPT_EMP_CREATE = 7,
        DEPT_EMP_VIEW = 8,
        DEPT_EMP_DELETE = 9,
        DEPT_EMP_EDIT = 10,


        // User Management 
        USER_VIEW = 71,
        USER_CREATE = 72,
        USER_EDIT = 73,
        USER_DELETE = 74,

        // Reports
        REPORT_VIEW = 75,
        REPORT_CREATE = 76,
        REPROT_EXPORT = 77,

        // Settings
        SETTINGS_VIEW = 78,
        SETTINGS_EDIT = 79,
        SETTINGS_SYSTEM = 80,

        // Session Management
        SESSION_VIEW = 81,
        SESSION_CREATE = 82,
        SESSION_EDIT = 83,
        SESSION_DELETE = 84

    }
}
