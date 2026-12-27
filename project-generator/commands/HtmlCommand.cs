using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace project_generator.commands
{
    /// <summary>
    /// Abstract base class for commands that modify the contents of a project's project.html or card.html documents.
    /// </summary>
    internal abstract class HtmlCommand
    {
        // If jobj is used as the json key, then it uses the entire JObject as a string.
        protected const string SELF_OBJ_KEY = "jobj";
        // Key used in commands to denote which json token should be used for this command.
        protected const string  JSON_KEY = "jkey";
        public string RunCommand(string projectHtml, in JObject projectJson, in HtmlProcessor processor)
        {
            // Use Regex to find all instances of the tag to replace.
            Regex commandRegex = new Regex($"{{{this.GetType().Name}[^{{}}]*}}");
            Match currentMatch = commandRegex.Match(projectHtml, 0);
            while(currentMatch.Success)
            {
                string replacementString = GetReplacedString(GetCommandParams(currentMatch.Value), projectJson, processor);
                if (replacementString == currentMatch.Value)
                {
                    throw new StackOverflowException("Infinite HtmlCommand found.");
                }
                // Remove the match from the html string.
                projectHtml = projectHtml.Remove(currentMatch.Index, currentMatch.Length);
                // Insert the replacement string.
                projectHtml = projectHtml.Insert(currentMatch.Index, replacementString);

                // Search for the next match, starting from the beginning of the newly added string.
                currentMatch = commandRegex.Match(projectHtml, currentMatch.Index);
            }

            return projectHtml;
        }

        /// <summary>
        /// Extracts all parameters of the command tag.
        /// </summary>
        /// <param name="commandString"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetCommandParams(in string commandString)
        {
            Dictionary<string, string> parameters = new();

            Regex paramRegex = new Regex("\\s.+=.+\\b");
            var matches = paramRegex.Matches(commandString);
            foreach(Match match in matches)
            {
                Match key = Regex.Match(match.Value, "\\s.+=");
                Match value = Regex.Match(match.Value, "=.+\\b");
                if (key.Success && value.Success && !parameters.ContainsKey(key.Value))
                {
                    parameters.Add(key.Value.Substring(1, key.Value.Length - 2), value.Value.Substring(1, value.Value.Length - 1));
                }
            }

            return parameters;
        }

        protected JToken GetJson(in JObject obj, string key)
        {
            if (key == SELF_OBJ_KEY)
            {
                return obj;
            }
            JToken? token = obj[key];
            if (token == null)
            {
                throw new NullReferenceException($"No key {key} found in {obj.Path}");
            }
            return token;
        }

        protected abstract string GetReplacedString(Dictionary<string, string> parameters, in JObject commandJson, in HtmlProcessor processor);
    }
}
