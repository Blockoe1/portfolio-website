using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace project_generator.commands
{
    /// <summary>
    /// Inserts a separate .html object and recursively runs commands on that object.
    /// </summary>
    internal class Insert : HtmlCommand
    {
        protected const string HTML_OBJ_KEY = "html";
        private const string AUTO_OBJECT_KEY = "auto";
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject currentJson, in JObject projectJson, in HtmlProcessor processor)
        {
            string replaceString = "";
            JToken token = GetJson(currentJson, parameters[JSON_KEY]);
            // If the token is an array, perform multiple inserts.
            if (token.Type == JTokenType.Array)
            {
                JToken[] arrayObjects = token.ToArray();
                bool isFirst = true;
                foreach(JToken arrayToken in arrayObjects)
                {
                    JObject arraySubJson;
                    if (arrayToken.Type == JTokenType.Object)
                    {
                        arraySubJson = arrayToken.ToObject<JObject>();
                    }
                    else
                    {
                        // If the array token isn't an object, create one as a wrapper around the token's value, which
                        // will be stored under the "auto" key.
                        arraySubJson = new JObject();
                        arraySubJson.Add(AUTO_OBJECT_KEY, arrayToken);
                    }
                    
                    string htmlString = "";
                    if (!isFirst)
                    {
                        htmlString += "\n";
                    }
                    htmlString += processor.ApplyCommands(processor.LoadHtmlObject(parameters[HTML_OBJ_KEY]), arraySubJson, projectJson);
                    isFirst = false;
                    replaceString += htmlString;
                }
            }
            else
            {
                replaceString = processor.ApplyCommands(processor.LoadHtmlObject(parameters[HTML_OBJ_KEY]), token.Value<JObject>(), projectJson);
            }


            return replaceString;
        }
    }
}
