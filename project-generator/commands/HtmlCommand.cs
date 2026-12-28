using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace project_generator.commands
{
    /// <summary>
    /// Abstract base class for commands that modify the contents of a project's project.html or card.html documents.
    /// </summary>
    internal abstract class HtmlCommand
    {
        // Key used in commands to denote which json token should be used for this command.
        protected const string  JSON_KEY = "jkey";
        private const string OPTIONAL_KEY = "required";
        protected const string AUTO_OBJECT_KEY = "auto";

        protected class SkipCommandException : Exception { }

        public string RunCommand(string projectHtml, in JObject currentJson, in JObject projectJson, in HtmlProcessor processor)
        {
            // Use Regex to find all instances of the tag to replace.
            Regex commandRegex = new Regex($"{{{this.GetType().Name}[^{{}}]*}}");
            Match currentMatch = commandRegex.Match(projectHtml, 0);
            while(currentMatch.Success)
            {
                // Get the proper indentation, so that indentation matches.
                string indent = GetIndentation(projectHtml, currentMatch.Index);

                string replacementString = "";
                try
                {
                    replacementString = ApplyIndent(GetReplacedString(GetCommandParams(currentMatch.Value), currentJson, projectJson, processor), indent);
                }
                catch (SkipCommandException)
                {
                    // Do nothing, simply replace with an empty string.
                }
                    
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
        /// Convers a JToken into a JObj.  If the token does not represent an object, get a newly created 
        /// object only storing the token at the key "auto."
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        protected static JObject GetAutoTokenObject(JToken token)
        {
            JObject jObj;
            if (token.Type == JTokenType.Object)
            {
                jObj = token.ToObject<JObject>();
            }
            else
            {
                // If the array token isn't an object, create one as a wrapper around the token's value, which
                // will be stored under the "auto" key.
                jObj = new JObject();
                jObj.Add(AUTO_OBJECT_KEY, token);
            }
            return jObj;
        }

        private static string GetIndentation(string projectHtml, int index)
        {
            string indent = string.Empty;
            while (projectHtml[index] != '\n' && index > 0)
            {
                index--;
            }
            index++;
            while (projectHtml[index] == ' ')
            {
                indent += ' ';
                index++;
            }
            return indent;
        }

        private static string ApplyIndent(in string htmlString, in string indent)
        {
            return htmlString.Replace("\n", "\n" + indent);
        }

        /// <summary>
        /// Extracts all parameters of the command tag.
        /// </summary>
        /// <param name="commandString"></param>
        /// <returns></returns>
        private static Dictionary<string, string> GetCommandParams(in string commandString)
        {
            Dictionary<string, string> parameters = new();

            Regex paramRegex = new Regex("\\s[^=]+=[^=} ]+");
            var matches = paramRegex.Matches(commandString);
            foreach(Match match in matches)
            {
                Match key = Regex.Match(match.Value, "\\s[^=]+=");
                Match value = Regex.Match(match.Value, "=[^=} ]+");
                if (key.Success && value.Success && !parameters.ContainsKey(key.Value))
                {
                    parameters.Add(key.Value.Substring(1, key.Value.Length - 2), value.Value.Substring(1, value.Value.Length - 1));
                }
            }

            return parameters;
        }

        protected static JToken GetJson(in JObject obj, string key, in Dictionary<string, string> parameters)
        {
            JToken? token = obj[key];
            if (token == null)
            {
                if (parameters.TryGetValue(OPTIONAL_KEY, out string? value1) && value1 == "false")
                {
                    throw new SkipCommandException();
                }
                else
                {
                    throw new NullReferenceException($"No key {key} found in {obj.Path}");
                }
                
            }
            return token;
        }

        protected abstract string GetReplacedString(Dictionary<string, string> parameters, in JObject currentJson, 
            in JObject projectJson, in HtmlProcessor processor);
    }
}
