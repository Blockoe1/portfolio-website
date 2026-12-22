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
            JToken token = commandJson[parameters[JSON_PARAM_KEY]];
            if (token == null)
            {
                throw new NullReferenceException($"No key {parameters[JSON_PARAM_KEY]} found in {commandJson.Path}");
            }
            return token.ToString();
        }
    }
}
