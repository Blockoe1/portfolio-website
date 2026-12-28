using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace project_generator.commands
{
    /// <summary>
    /// Inserts a file path for a project asset.
    /// </summary>
    internal class Asset : HtmlCommand
    {
        private const string ASSET_SUBDIRECTORY = "/assets/";
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject currentJson, 
            in JObject projectJson, in HtmlProcessor processor)
        {
            string fileName = currentJson[parameters[JSON_KEY]].ToString();

            string rawName = projectJson[ProjectManager.RAW_NAME_KEY].ToString();

            return ASSET_SUBDIRECTORY + rawName + "/" + fileName;
        }
    }
}
