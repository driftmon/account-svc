namespace AccountSvc.Authorization;

public static class Policies
{
    public const string Admin = "RequireAdminRole";
    public const string User = "RequireUserRole";
    public const string Csr = "RequireCsrRole";
    public const string Owner = "RequireAccountOwner";

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string User = "User";
        public const string Csr = "CSR";
    }
}
