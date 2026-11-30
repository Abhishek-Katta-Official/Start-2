namespace Matrimony.DataLayer;

public static class DatabaseConnection
{
    public const string ConnectionStringName = "Matrimony";

    public const string EnvironmentVariableName = "MATRIMONY_CONNECTION_STRING";

    public const string LocalDefault =
        "Server=(localdb)\\MSSQLLocalDB;Database=Matrimony;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
}
