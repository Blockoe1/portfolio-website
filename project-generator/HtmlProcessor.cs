using Newtonsoft.Json.Linq;
using project_generator.commands;
using System.Reflection;

namespace project_generator
{
    /// <summary>
    /// Responsible for loading and processing commands run on an html document.
    /// </summary>
    internal class HtmlProcessor
    {
        private static readonly HtmlCommand[] commands;
        private readonly string htmlObjectDirectory;
        protected readonly string websitePublicDirectory;

        static HtmlProcessor()
        {
            
            commands = GetAllCommands();
        }

        public HtmlProcessor(in string websitePublicDirectory, in string htmlObjectDirectory)
        {
            this.websitePublicDirectory = websitePublicDirectory;
            this.htmlObjectDirectory = htmlObjectDirectory;
        }

        /// <summary>
        /// Uses reflection to create an array of objects for every sublcass of HtmlCommand
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private static HtmlCommand[] GetAllCommands()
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
        private static bool IsClassOrSubclass(Type t1, Type t2)
        {
            return t1 == t2 || t1.IsSubclassOf(t2) || t2.IsSubclassOf(t1);
        }

        /// <summary>
        /// Loads an html object from the htmlObjects directory.
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public string LoadHtmlObject(string fileName)
        {
            string htmlPath = Path.Combine(htmlObjectDirectory, fileName + ".html");
            using (StreamReader fileReader = new(htmlPath))
            {
                return fileReader.ReadToEnd();
            }
        }

        public void WriteHtmlFile(in string projectRawName, in JObject projectJson, in string prefabFile, in string subdirectory)
        {
            string htmlPath = Path.Combine(websitePublicDirectory, subdirectory, projectRawName + ".html");

            string htmlText = LoadHtmlObject(prefabFile);

            htmlText = ApplySectionOverrides(htmlText, htmlPath);
            htmlText = ApplyCommands(htmlText, projectJson, projectJson);

            using (StreamWriter fileWriter = new(htmlPath, false))
            {
                fileWriter.Write(htmlText);
            }
        }

        /// <summary>
        /// Applies commands to a given .html string.
        /// </summary>
        /// <param name="htmlString"></param>
        /// <param name="currentJson"></param>
        /// <returns></returns>
        public string ApplyCommands(string htmlString, in JObject currentJson, in JObject projectJson)
        {
            // Apply commands.
            foreach (HtmlCommand command in commands)
            {
                htmlString = command.RunCommand(htmlString, currentJson, projectJson, this);
            }

            // Write the modified project and card text to the output file.
            return htmlString;
        }

        /// <summary>
        /// Applies prefab overrides of sections marked as override on the main file.
        /// </summary>
        /// <param name="htmlText"></param>
        /// <param name="htmlPath"></param>
        /// <returns></returns>
        private string ApplySectionOverrides(string htmlText, in string htmlPath)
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
            return htmlText;
        }
    }
}
