namespace eQ.Gold.Vista.API
{
    public static class AppConfigurationManager
    {
        public static IConfiguration AppSetting { get; }

        public static string ApiVersion
        {
            get
            {
                var configuredVersion = AppSetting["Deployment:Version"];
                return string.IsNullOrWhiteSpace(configuredVersion) ? "v1" : configuredVersion;
            }
        }

        public static string MasterConnectionString
        {
            get
            {
                var master = AppSetting.GetConnectionString("MasterConnection");
                return string.IsNullOrWhiteSpace(master) ? string.Empty : master;
            }
        }

        static AppConfigurationManager()
        {
            AppSetting = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                     .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddEnvironmentVariables()
                    .Build();
        }
    }
}