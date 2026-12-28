using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator.commands
{
    /// <summary>
    /// Responsible for determining the banner type and replacements.
    /// </summary>
    internal class Banner : HtmlCommand
    {
        private const string BANNER_FILE_PREFIX = "elements/banner-";
        protected const string TYPE_KEY = "type";

        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject currentJson,
            in JObject projectJson, in HtmlProcessor processor)
        {
            JObject bannerJson = GetJson(currentJson, parameters[JSON_KEY], parameters).ToObject<JObject>();
            if (bannerJson == null)
            {
                throw new JsonException("Json for banner must be an object.");
            }
            string type = bannerJson[TYPE_KEY]?.ToString() 
                ?? throw new JsonException("Banner json object must contain a type key.");
            string fileName = BANNER_FILE_PREFIX + type;

            string replaceString = processor.ApplyCommands(processor.LoadHtmlObject(fileName), bannerJson, projectJson);
            return replaceString;
        }
    }
}
