using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimSyntaxGen.JsonGeneration
{
    public class CodelistVersion
    {
        private string version = "";
        private string title = "";
        private string release = "";
        private string releaseDate = "";

        public CodelistVersion(string version, string title, string release, string releaseDate)
        {
            this.version = version;
            this.title = title;
            this.release = release;
            this.releaseDate = releaseDate;
        }

        public CodelistVersion() { }

        public string Version { get { return version; } set { version = value; } }

        public string Title { get { return title; } set {  title = value; } }
        public string Release { get { return release; } set { release = value; } }
        public string ReleaseDate { get {  return releaseDate; } set { releaseDate = value; } }

    }
}
