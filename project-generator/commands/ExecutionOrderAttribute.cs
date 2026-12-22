using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator.commands
{
    /// <summary>
    /// Attribute that can set the execution order of a given command.
    /// </summary>
    internal class ExecutionOrderAttribute : Attribute
    {
        public int Order { get; private set; }
        public ExecutionOrderAttribute(int order)
        {
            Order = order;
        }
    }
}
