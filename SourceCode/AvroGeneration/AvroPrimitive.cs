using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimSyntaxGen.AvroGeneration
{
    public class AvroPrimitive: JsonBase
    {
        private string name;

        public AvroPrimitive(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return this.name;
        }

        public string AsString()
        {
            return name;
        }
    }
}
