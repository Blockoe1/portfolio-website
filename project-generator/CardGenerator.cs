using Newtonsoft.Json.Linq;

namespace project_generator
{
    /// <summary>
    /// Responsible for generating the card.html file for a project.
    /// </summary>
    internal class CardGenerator
    {
        private const string CARDS_SUBDIRECTORY = "cards";
        private const string THUMBNAIL_ALT_SUFFIX = "-thumbnail";

        private readonly string websitePublicDirectory;

        private readonly string cardPrefab = "";
        private readonly string tagPrefab = "";

        public CardGenerator(in string websitePublicDirectory, string htmlObjectDirectory)
        {
            this.websitePublicDirectory = websitePublicDirectory;

            string LoadHtml(string fileName)
            {
                string htmlPath = Path.Combine(htmlObjectDirectory, fileName);
                using (StreamReader fileReader = new(htmlPath))
                {
                    return fileReader.ReadToEnd();
                }
            }

            // Load relevant html objects as strings
            cardPrefab = LoadHtml("card.html");
            tagPrefab = LoadHtml("tag.html");

        }

        /// <summary>
        /// Creates a card and writes it to the relevant card.html file.
        /// </summary>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        public void WriteCard(in string projectRawName, in JObject projectJson)
        {
            string cardHtmlPath = Path.Combine(websitePublicDirectory, CARDS_SUBDIRECTORY, projectRawName + ".html");

            string cardText = GenerateCard(projectRawName, projectJson);

            using (StreamWriter cardWriter = new(cardHtmlPath, false))
            {
                cardWriter.Write(cardText);
            }
        }

        /// <summary>
        /// Creates the html code as a string for a given project's card.
        /// </summary>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        public string GenerateCard(in string projectRawName, in JObject projectJson)
        {
            string cardText = cardPrefab;

            return cardText;
        }
    }
}
