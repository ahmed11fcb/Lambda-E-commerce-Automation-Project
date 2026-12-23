using System.Configuration;
using Microsoft.Extensions.Configuration;

public class ConfigManager
{
    public EnvironmentSetting environmentSetting {get;}

    private static ConfigManager instance;

    private ConfigManager()
    {
        var config = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("testingEnv.json", optional: false, reloadOnChange: true)
        .AddEnvironmentVariables();

        IConfiguration configuration = config.Build();

        environmentSetting = new EnvironmentSetting();
        configuration.GetSection("TestSettings").Bind(environmentSetting);
    }

    public EnvironmentSetting GetSettings()
    {
        return environmentSetting;
    }

    public static ConfigManager GetInstance()
    {
        if(instance == null)
        {
            instance = new ConfigManager();
            return instance;
        }

        return instance;
    }
}