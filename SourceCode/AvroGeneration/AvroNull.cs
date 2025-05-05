using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimSyntaxGen.AvroGeneration
{
    public class AvroNull: JsonBase
    {
        private string name = "";

        public AvroNull() { }

        public string GetName()
        {
            return this.name;
        }

        public string AsString()
        {
            return "\"null\"";
        }
    }
}
