using System.Configuration;


namespace project_generator
{
    /// <summary>
    /// Automatically grabs required application config settings such as file paths from the app.config file.
    /// </summary>
    internal struct Configs
    {
        public readonly string websitePublicDirectory;
        public readonly string projectDataDirectory;
        public Configs()
        {
            websitePublicDirectory = ConfigurationManager.AppSettings.Get(nameof(websitePublicDirectory)) ?? "";
            projectDataDirectory = ConfigurationManager.AppSettings.Get(nameof(projectDataDirectory)) ?? "";
        }
    }
}
