using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator.commands
{
    /// <summary>
    /// Inserts a separate .html object and recursively runs commands on that object.
    /// </summary>
    internal class Insert : HtmlCommand
    {
        protected const string HTML_OBJ_KEY = "html";
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject commandJson, in HtmlProcessor processor)
        {
            throw new NotImplementedException();
        }
    }
}
