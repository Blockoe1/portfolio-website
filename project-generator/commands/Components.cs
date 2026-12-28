using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace project_generator.commands
{
    /// <summary>
    /// Uses a "key component" system, where a JObject's keys are loaded as html objects and the corresponding token.
    /// is used for their parameters.
    /// </summary>
    internal class Components : HtmlCommand
    {
        private const string COMPONENTS_SUBDIRECTORY = "components";
        private const string COMPONENT_SEPARATOR = "\n\n";
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject currentJson, 
            in JObject projectJson, in HtmlProcessor processor)
        {
            JToken token = GetJson(currentJson, parameters[JSON_KEY], parameters);
            // Component token MUST be an object.
            JObject componentsObj = token.ToObject<JObject>() 
                ?? throw new JsonException($"Invalid json token of type {token.Type} used for component command.  " +
                $"Must be a JSON object.");

            string finalOutput = "";
            bool isFirst = true;
            foreach (var component in componentsObj)
            {
                if (!isFirst)
                {
                    finalOutput += COMPONENT_SEPARATOR;
                }
                else
                {
                    isFirst = false;
                }

                // Get the JsonObject that will be used by the added component.
                JObject componentObj = GetAutoTokenObject(component.Value);

                // Use the key as the name of the component object to get.
                string componentHtmlPath = GetComponentPath(component.Key);
                finalOutput += processor.ApplyCommands(processor.LoadHtmlObject(componentHtmlPath), componentObj, projectJson);
            }

            return finalOutput;
        }

        private static string GetComponentPath(string componentKey)
        {
            // Remove all numbers from the end of the string.
            int lastIndex = componentKey.Length - 1;
            while (char.IsDigit(componentKey[lastIndex]))
            {
                lastIndex--;
            }
            componentKey = componentKey.Substring(0, lastIndex + 1);
            return Path.Combine(COMPONENTS_SUBDIRECTORY, componentKey);
        }
    }
}
