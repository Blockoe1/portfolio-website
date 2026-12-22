using Newtonsoft.Json.Linq;
using project_generator.commands;
using System.Reflection;

namespace project_generator
{
    /// <summary>
    /// Responsible for generating the project.html page from a project's .json representation.
    /// </summary>
    internal class ProjectGenerator : HtmlGenerator
    {
        private const string CATEGORY_KEY = "category";

        private readonly HtmlCommand[] commands;

        public ProjectGenerator(in string websitePublicDirectory, in string htmlObjectDirectory)
            : base(websitePublicDirectory, htmlObjectDirectory, "project-page.html")
        {
            this.commands = GetAllCommands();
        }

        /// <summary>
        /// Uses reflection to create an array of objects for every sublcass of HtmlCommand
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private HtmlCommand[] GetAllCommands()
        {
            //TODO: Use reflection to initialize an array of all commands to be run.
            List<HtmlCommand> commands = new();
            var commandAssembly = Assembly.GetAssembly(typeof(HtmlCommand));
            if (commandAssembly != null)
            {
                foreach (Type type in commandAssembly.GetTypes())
                {
                    if (type.IsInterface || type.IsAbstract)
                    {
                        continue;
                    }

                    // Create an instance of every HtmlCommand and store them in the commands array.
                    if (IsClassOrSubclass(type, typeof(HtmlCommand)))
                    {
                        if (Activator.CreateInstance(type) is HtmlCommand cmd)
                        {
                            commands.Add(cmd);
                        }

                    }

                }
            }
            else
            {
                throw new Exception($"Error loading assembly of {nameof(HtmlCommand)}");
            }
            return commands.ToArray();
        }

        /// <summary>
        /// Checks if two types are the same or if they are subclasses of each other.
        /// </summary>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <returns></returns>
        public static bool IsClassOrSubclass(Type t1, Type t2)
        {
            return t1 == t2 || t1.IsSubclassOf(t2) || t2.IsSubclassOf(t1);
        }

        /// <summary>
        /// Creates the contents of the project.html file based on the prefab
        /// </summary>
        /// <param name="projectRawName"></param>
        /// <param name="projectJson"></param>
        /// <param name="htmlPath"></param>
        /// <returns></returns>
        public override string GenerateHtmlString(in string projectRawName, in JObject projectJson, in string htmlPath)
        {
            string projectText = prefabString;
            // Apply section overrides from the original document.
            projectText = ApplySectionOverrides(projectText, htmlPath);

            // Apply commands.
            foreach(HtmlCommand command in commands)
            {
                projectText = command.RunCommand(projectText, projectJson);
            }

            // Write the modified project and card text to the output file.
            return projectText;
        }

        /// <summary>
        /// Applies prefab overrides of sections marked as override on the main file.
        /// </summary>
        /// <param name="projectText"></param>
        /// <param name="htmlPath"></param>
        /// <returns></returns>
        private string ApplySectionOverrides(string projectText, in string htmlPath)
        {
            // If the file already exists, then read the existing project.html document.
            string originalProject = "";
            if (File.Exists(htmlPath))
            {
                using (StreamReader reader = new(htmlPath))
                {
                    originalProject = reader.ReadToEnd();
                }
            }
            if (originalProject != "")
            {
                // TODO: Process section overrides.
            }


            return projectText;
        }

        /// <summary>
        /// Gets the subdirectory corresponding to a project's category to save it's project.html file to.
        /// </summary>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        protected override string GetSubdirectory(in JObject projectJson)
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
