using Newtonsoft.Json.Linq;

namespace project_generator.commands
{
    /// <summary>
    /// Abstract base class for commands that modify the contents of a project's project.html or card.html documents.
    /// </summary>
    internal abstract class Command
    {
        public abstract string ApplyCommand(in string projectHtml, in JObject projectJson, in string baseHtml);
    }
}
