using Newtonsoft.Json.Linq;

namespace project_generator.commands
{
    /// <summary>
    /// Performs a simple replace function to insert text from the project json.
    /// </summary>
    internal class Replace : HtmlCommand
    {
        
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject commandJson, in HtmlProcessor processor)
        {
            return GetJson(commandJson, parameters[JSON_KEY]).ToString();
        }
    }
}
