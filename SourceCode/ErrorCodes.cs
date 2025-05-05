// Product: CimSyntaxGen
// Author: Alexander Balka
// Date: 20230812
///////////////////////////////////////////////////////////////////////////////


using System;
using System.Windows.Forms;

namespace CimSyntaxGen
{
    public static class ErrorCodes
    {
        public static readonly string[] ERROR_001 = { "SYG-ERROR_001", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_002 = { "SYG-ERROR_002", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_003 = { "SYG-ERROR_003", "No file name for storing JSON data specified!" };
        public static readonly string[] ERROR_004 = { "SYG-ERROR_004", "Error on writing JSON data to file!" };
        public static readonly string[] ERROR_005 = { "SYG-ERROR_005", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_006 = { "SYG-ERROR_006", "Loading custom configuration failed, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_007 = { "SYG-ERROR_007", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_008 = { "SYG-ERROR_008", "Erro on getting configuration value!" };
        public static readonly string[] ERROR_009 = { "SYG-ERROR_009", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_010 = { "SYG-ERROR_010", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_011 = { "SYG-ERROR_011", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_012 = { "SYG-ERROR_012", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_013 = { "SYG-ERROR_013", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_014 = { "SYG-ERROR_014", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_015 = { "SYG-ERROR_015", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_016 = { "SYG-ERROR_016", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_017 = { "SYG-ERROR_017", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_018 = { "SYG-ERROR_018", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_019 = { "SYG-ERROR_019", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_020 = { "SYG-ERROR_020", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_021 = { "SYG-ERROR_021", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_022 = { "SYG-ERROR_022", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_023 = { "SYG-ERROR_023", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_024 = { "SYG-ERROR_024", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_025 = { "SYG-ERROR_025", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_026 = { "SYG-ERROR_026", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_027 = { "SYG-ERROR_027", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_028 = { "SYG-ERROR_028", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_029 = { "SYG-ERROR_029", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_030 = { "SYG-ERROR_030", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_031 = { "SYG-ERROR_031", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_032 = { "SYG-ERROR_032", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_033 = { "SYG-ERROR_033", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_034 = { "SYG-ERROR_034", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_035 = { "SYG-ERROR_035", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_036 = { "SYG-ERROR_036", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_037 = { "SYG-ERROR_037", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_038 = { "SYG-ERROR_038", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_039 = { "SYG-ERROR_039", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_040 = { "SYG-ERROR_040", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_041 = { "SYG-ERROR_041", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_042 = { "SYG-ERROR_042", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_043 = { "SYG-ERROR_043", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_044 = { "SYG-ERROR_044", "Invalid cardinality!" };
        public static readonly string[] ERROR_045 = { "SYG-ERROR_045", "Invalid cardinality!" };
        public static readonly string[] ERROR_046 = { "SYG-ERROR_046", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_047 = { "SYG-ERROR_047", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_048 = { "SYG-ERROR_048", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_049 = { "SYG-ERROR_049", "Internal system error, please inform CimSyntaxGen's support!" };
        public static readonly string[] ERROR_050 = { "SYG-ERROR_050", "Error on saving AsciiDoc to file!" };
        public static readonly string[] ERROR_051 = { "SYG-ERROR_051", "Error on AsciiDoc generation: There is no root element in the package!" };
        public static readonly string[] ERROR_052 = { "SYG-ERROR_052", "Error on AsciiDoc generation" };
        public static readonly string[] ERROR_053 = { "SYG-ERROR_053", "Error on saving Logo image for AsciiDoc!" };
        public static readonly string[] ERROR_054 = { "SYG-ERROR_054", "Error in Main: " };
        public static readonly string[] ERROR_055 = { "SYG-ERROR_055", "Multi-Inheritance for element: " };
        public static readonly string[] ERROR_056 = { "SYG-ERROR_056", "Error on JSON generation!" };
        public static readonly string[] ERROR_057 = { "SYG-ERROR_057", "Error on JSON generation!" };
        public static readonly string[] ERROR_058 = { "SYG-ERROR_058", "Error on codelist XSD generation: " };
        public static readonly string[] ERROR_059 = { "SYG-ERROR_059", "Error on codelist XSD generation: " };
        public static readonly string[] ERROR_060 = { "SYG-ERROR_060", "Internal system error on menu selection!" };
        public static readonly string[] ERROR_061 = { "SYG-ERROR_061", "Internal system error on RDF generation!" };
        public static readonly string[] ERROR_062 = { "SYG-ERROR_062", "Internal system error on RDF generation!" };
        public static readonly string[] ERROR_063 = { "SYG-ERROR_063", "Internal system error on XSD generation!" };
        public static readonly string[] ERROR_064 = { "SYG-ERROR_064", "Internal system error on XSD generation!" };


        public static void ShowException(string[] error, Exception ex)
        {
            MessageBox.Show(error[0] + ": " + error[1] + "\n" + ex.Message + "\n" + ex.StackTrace,
                "Exception",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

        }

        public static void ShowException(string[] error, string message, Exception ex)
        {
            MessageBox.Show(error[0] + ": " + error[1] + "\n" + message + "\n" + ex.Message + "\n" + ex.StackTrace,
                "Exception",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

        }

        public static void ShowError(string[] error)
        {
            MessageBox.Show(error[0] + ": " + error[1],
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
        }

        public static void ShowError(string[] error, string message)
        {
            MessageBox.Show(error[0] + ": " + error[1] + message,
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
        }
    }
}
