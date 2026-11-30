namespace PortfolioMvc.Infrastructure.Persistence.Connects;

public sealed class ConnectionStrings
{
    private ConnectionStrings(string? socialPublishing, string? redis)
    {
        SocialPublishing = socialPublishing;
        Redis = redis;
    }

    public string? SocialPublishing { get; }
    public string? Redis { get; }

    public static ConnectionStrings FromConfiguration(IConfiguration configuration) => new(
        configuration.GetConnectionString("SocialPublishing") ?? configuration.GetConnectionString("DefaultConnection"),
        configuration.GetConnectionString("Redis"));
}
