using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace project_generator
{
    /// <summary>
    /// Object that manages the project database.
    /// </summary>
    internal class ProjectManager
    {
        public const string RAW_NAME_KEY = "raw-name";
        private const string CATEGORY_KEY = "category";
        private const string TEMPLATE_FILE_NAME = "project-template";
        private static readonly string projectsJsonDirectory;

        private static string[] projects;

        public static IReadOnlyCollection<string> Projects => projects;


        static ProjectManager()
        {
            projectsJsonDirectory = Paths.projectsJsonDirectory;
            RefreshProjects();
        }

        public static void RefreshProjects()
        {
            List<string> projectsList = new();
            foreach (string projectPath in Directory.GetFiles(projectsJsonDirectory))
            {
                string rawName = Path.GetFileNameWithoutExtension(projectPath);
                // Skip the template and invalid paths.
                if (rawName == TEMPLATE_FILE_NAME || projectPath == "" || projectPath == null)
                {
                    continue;
                }
                projectsList.Add(rawName);
            }
            projects = projectsList.ToArray();

        }

        /// <summary>
        /// Generates a project.html and card.html files based on the data from the corresponding .json file.
        /// </summary>
        /// <param name="jsonPath"></param>
        public static void GenerateProject(string projectRawName, in HtmlProcessor htmlProcessor)
        {
            JObject projectJson = GetProjectJObject(projectRawName);

            // Write the project page file.
            htmlProcessor.WriteHtmlFile(projectRawName, projectJson, "project-page", GetProjectSubdirectory(projectJson));
            // Write the card file.
            htmlProcessor.WriteHtmlFile(projectRawName, projectJson, "card", "cards");
        }

        private static JObject GetProjectJObject(string projectRawName)
        {
            string jsonPath = GetJsonPath(projectRawName);

            // Read the contents of the json as a dictionary of strings for commands to reference.
            string jsonString = "";
            using (StreamReader fileReader = new(jsonPath))
            {
                jsonString = fileReader.ReadToEnd();
            }
            JObject projectObj = JObject.Parse(jsonString);
            //Add the project's raw name to the json object.
            projectObj.Add(RAW_NAME_KEY, projectRawName);

            return projectObj;
        }

        /// <summary>
        /// Gets the path to a .json file that stores data for a given project.
        /// </summary>
        /// <param name="projectRawName">the raw name of the project to get the json file of.</param>
        /// <returns></returns>
        private static string GetJsonPath(string projectRawName)
        {
            return Path.Combine(projectsJsonDirectory, projectRawName + ".json");
        }

        /// <summary>
        /// Gets the subdirectory corresponding to a project's category to save it's project.html file to.
        /// </summary>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private static string GetProjectSubdirectory(in JObject projectJson)
        {
            // Get the subdirectory of the category folder that the project should go in.
            string projectCategory = projectJson[CATEGORY_KEY]?.ToString() ?? "";
            if (!Directory.Exists(Path.Combine(Paths.websitePublicDirectory, projectCategory)))
            {
                throw new Exception($"Subdirectory {projectCategory} does not exist in the website folder's public directory.");
            }
            return projectCategory;
        }
    }
}
