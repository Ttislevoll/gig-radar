namespace template.Domain.Entities;

public static class ApplicationRole
{
    public const string Admin = "Admin";
    public const string User = "User";
    
    public static class Industry
    {
        public const string FinanceUser = "IndustryFinanceUser";
        public const string OperationUser = "IndustryOperationUser";
        public const string SuperUser = "IndustrySuperUser";
    }
}

public enum ApplicationRoleType
{
    Admin,
    User,
    IndustryFinanceUser,
    IndustryOperationUser,
    IndustrySuperUser
}

