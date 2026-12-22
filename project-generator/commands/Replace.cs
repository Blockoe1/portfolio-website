using Newtonsoft.Json.Linq;

namespace project_generator.commands
{
    /// <summary>
    /// Performs a simple replace function to insert text from the project json.
    /// </summary>
    internal class Replace : HtmlCommand
    {
        private const string JSON_PARAM_KEY = "key";
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject commandJson)
        {
            return commandJson[parameters[JSON_PARAM_KEY]].ToString();
        }
    }
}
