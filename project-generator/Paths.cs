using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator
{
    /// <summary>
    /// Static class that stores all relevant file paths that multiple objects need.
    /// </summary>
    internal class Paths
    {


        private const string HTML_OBJECTS_PATH = "html-objects";
        private const string PROJECTS_PATH = "projects";

        public static string websitePublicDirectory { get; private set;  }
        public static string projectsJsonDirectory { get; private set; }
        public static string htmlObjectsDirectory { get; private set; }

        // Static constructor automatically called before any members are referenced.
        static Paths()
        {
            Initialize(new Configs());
        }

        /// <summary>
        /// Initializes all relevant paths based on the given config file.
        /// </summary>
        /// <param name="configs"></param>
        public static void Initialize(Configs configs)
        {

            websitePublicDirectory = configs.websitePublicDirectory;
            projectsJsonDirectory = Path.Combine(configs.projectDataDirectory, PROJECTS_PATH);
            htmlObjectsDirectory = Path.Combine(configs.projectDataDirectory, HTML_OBJECTS_PATH);
        }
    }
}
