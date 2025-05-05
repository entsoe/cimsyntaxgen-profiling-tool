using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimSyntaxGen.JsonMaster
{
    public class JsonString : JsonBase
    {
        private string value;

        public JsonString(string value) 
        {
            this.value = value;
        }

        public string GetValue() { return value; }

        public string AsString() { return "\"" + value + "\""; }

        public string GetName() { return ""; }
    }
}
