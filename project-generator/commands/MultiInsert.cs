using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator.commands
{
    /// <summary>
    /// Inserts multiple copies of an html object based on a json array and inserts
    /// </summary>
    internal class MultiInsert : Insert
    {
        protected override string GetReplacedString(Dictionary<string, string> parameters, in JObject commandJson, in HtmlProcessor processor)
        {
            return base.GetReplacedString(parameters, commandJson, processor);
        }
    }
}
