using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator.commands
{
    /// <summary>
    /// Inserts a slideshow and relevant photos/captions.  Cannot use insert as slideshows have to mark the current, next, and prev.
    /// </summary>
    internal class Slideshow : HtmlCommand
    {
        private const string SLIDESHOW_FILE = "elements/slideshow";
        private const string SLIDESHOW_ITEM_FILE = "elements/slideshow-item";
        private const string ITEMS_MARKER = "{SlideshowItems}";
        private static readonly string[] MARKER_CLASSES = { " current", " next", " prev" };
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject currentJson,
            in JObject projectJson, in HtmlProcessor processor)
        {
            string itemsString = "";

            JToken token = GetJson(currentJson, parameters[JSON_KEY], parameters);
            if (token.Type != JTokenType.Array)
            {
                throw new JsonException($"Slideshow JSON token {parameters[JSON_KEY]} must be an array.");
            }

            JToken[] arrayTokens = token.ToArray();
            if (arrayTokens.Length < 3)
            {
                throw new JsonException($"Slideshow {parameters[JSON_KEY]} must contain at least three elements.");
            }
            for (int i = 0; i < arrayTokens.Length; i++)
            {
                if (arrayTokens[i].Type != JTokenType.Object)
                {
                    throw new JsonException($"Invalid token type {arrayTokens[i].Type} used for slideshow command.");
                }
                JObject arraySubJson = arrayTokens[i].ToObject<JObject>();

                string currentItemString = processor.LoadHtmlObject(SLIDESHOW_ITEM_FILE);

                // Add the current/prev/next marker classes.
                string marker = i < MARKER_CLASSES.Length ? MARKER_CLASSES[i] : "";
                currentItemString = currentItemString.Replace("#", marker);

                currentItemString = processor.ApplyCommands(currentItemString, arraySubJson, projectJson);

                if (i > 0)
                {
                    itemsString += '\n';
                }
                itemsString += currentItemString;
            }

            string slideshowString = processor.LoadHtmlObject(SLIDESHOW_FILE);
            slideshowString = slideshowString.Replace(ITEMS_MARKER, itemsString);

            return slideshowString;
        }
    }
}
