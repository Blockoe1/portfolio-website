using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator
{
    /// <summary>
    /// Responsible for generating the project.html page from a project's .json representation.
    /// </summary>
    internal class ProjectGenerator
    {
        private readonly string websitePublicDirectory;

        public ProjectGenerator(in string websitePublicDirectory)
        {
            this.websitePublicDirectory = websitePublicDirectory;
        }
    }
    
}
