using Newtonsoft.Json.Linq;
using project_generator.commands;

namespace project_generator
{
    /// <summary>
    /// Responsible for generating the card.html file for a project.
    /// </summary>
    internal class CardGenerator : HtmlGenerator
    {
        private readonly string tagPrefab = "";
        private readonly Replace replaceCommand = new();

        public CardGenerator(in string websitePublicDirectory, string htmlObjectDirectory) 
            : base(websitePublicDirectory, htmlObjectDirectory, "card.html")
        {
            tagPrefab = LoadHtmlObject("card-tag.html");
        }

        protected override string GetSubdirectory(in JObject projectJson)
        {
            return "cards";
        }

        public override string GenerateHtmlString(in string projectRawName, in JObject projectJson, in string htmlPath)
        {
            string cardText = prefabString;

            // Use existing replace command object to replace raw-name, category, display name, and subtitles.
            // TODO: Make Replace command and utilize it here.
            cardText = replaceCommand.RunCommand(cardText, projectJson);

            // Generate all tags and replace the #tags# marker with the new tags string.
            string[] tags = projectJson["card-tags"].ToObject<string[]>();
            string allTags = "";
            foreach (string tag in tags)
            {
                allTags = tagPrefab.Replace("#tag-string#", tag) + '\n';
            }
            cardText = cardText.Replace("#tags#", allTags);

            return cardText;
        }
    }
}
