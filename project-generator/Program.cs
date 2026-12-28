using Newtonsoft.Json.Linq;

namespace project_generator
{
    internal static class Program
    {
        private static readonly HtmlProcessor htmlProcessor = 
            new HtmlProcessor(Paths.websitePublicDirectory, Paths.htmlObjectsDirectory);

        static void Main(string[] args)
        {
            // Read all project .json files from the projects directory.

            
            Console.WriteLine("Welcome to portfolio website generator.");

            Action? nextAction = null;
            bool isRunning = true;
            while(isRunning)
            {
                nextAction = Menu.DisplayMenu("\n\nEnter a choice: ",
                    new MenuItem("Generate Project by Raw Name", m_GenerateByName),
                    new MenuItem("Generate Project by Selection", m_GenerateBySelection),
                    new MenuItem("Generate All Projects", m_GenerateAll)
                );

                if (nextAction == null)
                {
                    isRunning = false;
                    break;
                }
                else
                {
                    nextAction?.Invoke();
                }
            }
            
        }

        public static void GenerateProject(string projectRawName)
        {
            Console.WriteLine($"Generating {projectRawName}...");
            try
            {
                ProjectManager.GenerateProject(projectRawName, htmlProcessor);
                Console.WriteLine($"Successfully generated {projectRawName}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred while generating project " +
                    $"{projectRawName}.json:\n{ex}");
            }
        }


        #region Menu Level 1
        private static void m_GenerateByName()
        {
            Console.Write("\nEnter the raw name of the project to generate:");
            string? projectRawName = Console.ReadLine();
            if (projectRawName != null && File.Exists(Path.Combine(Paths.projectsJsonDirectory, projectRawName + ".json")))
            {
                GenerateProject(projectRawName);
            }
            else
            {
                Console.WriteLine($"No project named {projectRawName} exists.");
            }
        }

        private static void m_GenerateBySelection()
        {
            ProjectManager.RefreshProjects();

            List<MenuItem> projectMenuItems = new();
            foreach(string projectRawName in ProjectManager.Projects)
            {
                projectMenuItems.Add(new MenuItem(projectRawName, () => GenerateProject(projectRawName)));
            }

            Action? projectAction = null;
            projectAction = Menu.DisplayMenu("\nSelect a project to generate: ", projectMenuItems.ToArray());
            projectAction?.Invoke();
        }

        private static void m_GenerateAll()
        {
            Console.WriteLine("\nGenerating all projects...");
            ProjectManager.RefreshProjects();
            foreach(string projectRawName in ProjectManager.Projects)
            {
                GenerateProject(projectRawName);
            }
        }
        #endregion
    }
}