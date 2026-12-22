using Newtonsoft.Json.Linq;

namespace project_generator
{
    internal static class Program
    {
        public const string RAW_NAME_KEY = "raw-name";
        private const string TEMPLATE_FILE_NAME = "project-template";
        private static CardGenerator cardGenerator = new CardGenerator(Paths.websitePublicDirectory, Paths.htmlObjectsDirectory);
        private static ProjectGenerator projectGenerator = new ProjectGenerator(Paths.websitePublicDirectory, Paths.htmlObjectsDirectory);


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
            //Add the project's raw name to the json object.
            projectObj.Add(RAW_NAME_KEY, projectRawName);

            // Generate the project first, as it if it fails the card should not be generated.
            //projectGenerator.GenerateFile(projectRawName, projectObj);

            // Generate the card.
            cardGenerator.GenerateFile(projectRawName, projectObj);
        }
    }
}