using Newtonsoft.Json.Linq;

namespace project_generator
{
    internal static class Program
    {
        public const string RAW_NAME_KEY = "raw-name";
        private const string TEMPLATE_FILE_NAME = "project-template";
        private const string CATEGORY_KEY = "category";

        private static readonly HtmlProcessor htmlProcessor = 
            new HtmlProcessor(Paths.websitePublicDirectory, Paths.htmlObjectsDirectory);

        static void Main(string[] args)
        {
            // Read all project .json files from the projects directory.
            foreach (string projectPath in Directory.GetFiles(Paths.projectsJsonDirectory))
            {
                // Skip the template and invalid paths.
                if (Path.GetFileNameWithoutExtension(projectPath) == TEMPLATE_FILE_NAME || projectPath == "" || projectPath == null)
                {
                    continue;
                }

                GenerateProject(projectPath);
            }

            Console.WriteLine("\n\nFinished generating projects.\nPress enter key to exit...");

            bool hasContinued = false;
            while(!hasContinued)
            {
                hasContinued = Console.ReadLine() != null;
            }
        }

        /// <summary>
        /// Generates a project.html and card.html files based on the data from the corresponding .json file.
        /// </summary>
        /// <param name="jsonPath"></param>
        private static void GenerateProject(string jsonPath)
        {
            string projectRawName = Path.GetFileNameWithoutExtension(jsonPath);
            try
            {
                JObject projectJson = GetJObject(jsonPath);

                // Write the project page file.
                htmlProcessor.WriteHtmlFile(projectRawName, projectJson, "project-page", GetProjectSubdirectory(projectJson));
                // Write the card file.
                htmlProcessor.WriteHtmlFile(projectRawName, projectJson, "card", "cards");

                Console.WriteLine($"Succesfully generated {projectRawName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred while generating project " +
                    $"{projectRawName}.json:\n{ex}");
            }
            
        }

        public static JObject GetJObject(string jsonPath)
        {
            string projectRawName = Path.GetFileNameWithoutExtension(jsonPath);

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
        /// Gets the subdirectory corresponding to a project's category to save it's project.html file to.
        /// </summary>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string GetProjectSubdirectory(in JObject projectJson)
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