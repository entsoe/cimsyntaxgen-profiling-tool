using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimSyntaxGen.JsonMaster
{
    public class JsonComparer: IComparer<JsonBase>
    {
        public int Compare(JsonBase jBaseA, JsonBase jBaseB)
        {
            if(jBaseA == null || jBaseB == null) return 0;
            return String.Compare(jBaseA.GetName(), jBaseB.GetName());
        }
    }
}
