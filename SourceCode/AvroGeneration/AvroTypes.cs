using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimSyntaxGen.AvroGeneration
{
    public class AvroTypes
    {
        public static string RECORD = "record";
        public static string ARRAY  = "array";
        public static string ENUM = "enum";
        public static string MAP = "map";
        public static string FIXED = "fixed";
        public static string PRIM_BOOLEAN = "boolean";
        public static string PRIM_INT = "int";
        public static string PRIM_LONG = "long";
        public static string PRIM_FLOAT = "float";
        public static string PRIM_DOUBLE = "double";
        public static string PRIM_BYTES = "bytes";
        public static string PRIM_STRING = "string";
        public static string LOG_DECIMAL = "decimal";
        public static string LOG_DATE = "date";
        public static string LOG_TIMESTAMP_MILLIS = "timestamp-millis";
        public static string LOG_TIME_MILLIS = "time-millis";
        public static string LOG_DURATION = "duration";
    }
}
