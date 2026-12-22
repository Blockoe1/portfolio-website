using Newtonsoft.Json.Linq;

namespace project_generator
{
    internal static class Program
    {
        private const string CATEGORY_KEY = "category";
        private const string TEMPLATE_FILE_NAME = "project-template";

        private static string projectPrefab = "";
        private static CardGenerator cardGenerator = new CardGenerator(Paths.websitePublicDirectory, Paths.htmlObjectsDirectory);

        static void Main(string[] args)
        {
            Init();

            // Read all project .json files from the projects directory.
            foreach (string projectPath in Directory.GetFiles(Paths.projectsJsonDirectory))
            {
                // Skip the template and invalid paths.
                if (Path.GetFileNameWithoutExtension(projectPath) == TEMPLATE_FILE_NAME || projectPath == "" || projectPath == null)
                {
                    continue;
                }

                try
                {
                    GenerateProject(projectPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception occurred while generating project " +
                        $"{Path.GetFileNameWithoutExtension(projectPath)}.json:\n{ex}");
                }
            }

            Console.WriteLine("\n\nFinished generating projects.\nPress enter key to exit...");

            bool hasContinued = false;
            while(!hasContinued)
            {
                hasContinued = Console.ReadLine() != null;
            }
        }

        /// <summary>
        /// Initializes all global public data.
        /// </summary>
        private static void Init()
        {
            // Read the project-prefab.html and card-prefab.html files.
            using (StreamReader projectPrefabReader = new(configs.projectPrefabPath))
            {
                projectPrefab = projectPrefabReader.ReadToEnd();
            }
        }

        /// <summary>
        /// Generates a project.html and card.html files based on the data from the corresponding .json file.
        /// </summary>
        /// <param name="jsonPath"></param>
        private static void GenerateProject(string jsonPath)
        {
            string projectRawName = Path.GetFileNameWithoutExtension(jsonPath);

            // Read the contents of the json as a dictionary of strings for commands to reference.
            string jsonString = "";
            using (StreamReader fileReader = new(jsonPath))
            {
                jsonString = fileReader.ReadToEnd();
            }
            JObject projectObj = JObject.Parse(jsonString);

            // Get the subdirectory of the category folder that the project should go in.
            string projectCategory = projectObj[CATEGORY_KEY]?.ToString() ?? "";
            string categoryDirectory = Path.Combine(configs.websitePublicDirectory, projectCategory);
            if (!Directory.Exists(categoryDirectory))
            {
                throw new Exception($"Subdirectory {projectCategory} does not exist in the website folder's public directory.");
            }

            // Get the path to the corresponding project.html and card.html files.
            string projectHtmlPath = Path.Combine(categoryDirectory, projectRawName + ".html");

            // If the file already exists, then read the existing project.html document.
            string originalProject = "";
            if (File.Exists(projectHtmlPath))
            {
                using (StreamReader reader = new(projectHtmlPath))
                {
                    originalProject = reader.ReadToEnd();
                }
            }

            // Apply commands.
            string projectText = projectPrefab;


            // Write the modified project and card text to the output file.
            using (StreamWriter projectWriter = new(projectHtmlPath, false))
            {
                projectWriter.Write(projectText);
            }
        }
    }
}