namespace LanManager.Data.Roles;

public static class Roles
{
    public const string Admin = nameof(Admin);
    public const string SubAdmin = nameof(SubAdmin);
    public const string Enroller = nameof(Enroller);
    public const string Guard = nameof(Guard);
    public const string Client = nameof(Client);

    //Shorthands for multiple roles
    public static readonly string[] AllRoles = [Admin, SubAdmin, Enroller, Guard, Client];
    public const string ScanInScope = Admin + "," + SubAdmin;
    public const string Event = Admin + "," + SubAdmin;
}
