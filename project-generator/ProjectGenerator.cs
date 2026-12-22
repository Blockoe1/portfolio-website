using Newtonsoft.Json.Linq;
using project_generator.commands;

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
            //TODO: Use reflection to initialize an array of all commands to be run.

        }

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
