using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator
{
    /// <summary>
    /// Abstract base class for objects that generate .html files.
    /// </summary>
    internal abstract class HtmlGenerator
    {
        protected readonly string websitePublicDirectory;
        private readonly string htmlObjectDirectory;

        protected readonly string prefabString = "";

        public HtmlGenerator(in string websitePublicDirectory, in string htmlObjectDirectory, string prefabFileName)
        {
            this.websitePublicDirectory = websitePublicDirectory;
            this.htmlObjectDirectory = htmlObjectDirectory;
            prefabString = LoadHtmlObject(prefabFileName);
        }

        /// <summary>
        /// Loads an html object from the htmlObjects directory.
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        protected string LoadHtmlObject(string fileName)
        {
            string htmlPath = Path.Combine(htmlObjectDirectory, fileName);
            using (StreamReader fileReader = new(htmlPath))
            {
                return fileReader.ReadToEnd();
            }
        }

        /// <summary>
        /// Generates a new .html file and writes it to the website at it's proper location.
        /// </summary>
        /// <param name="projectRawName"></param>
        /// <param name="projectJson"></param>
        public void GenerateFile(in string projectRawName, in JObject projectJson)
        {
            string htmlPath = Path.Combine(websitePublicDirectory, GetSubdirectory(projectJson), projectRawName + ".html");

            string htmlText = GenerateHtmlString(projectRawName, projectJson, htmlPath);

            using (StreamWriter fileWriter = new(htmlPath, false))
            {
                fileWriter.Write(htmlText);
            }
        }

        /// <summary>
        /// Gets the subdirectory of the website's public directory that the .html file should be exported to.
        /// </summary>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        protected abstract string GetSubdirectory(in JObject projectJson);

        /// <summary>
        /// Generates an .html text string for a given project.
        /// </summary>
        /// <param name="projectRawName"></param>
        /// <param name="projectJson"></param>
        /// <returns></returns>
        public abstract string GenerateHtmlString(in string projectRawName, in JObject projectJson, in string htmlPath);
    }
}
