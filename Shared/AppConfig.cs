namespace Global;

public class AppConfig
{
    public static string KEY = Environment.GetEnvironmentVariable("JWT_KEY");
    public static string ISSUER = Environment.GetEnvironmentVariable("JWT_ISSUER");
    public static string AUDIENCE = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
}