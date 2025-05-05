/////////////////////////////////////////////////////////////////////////////////////////
// Author: Alexander Balka
// Date: 20221018
/////////////////////////////////////////////////////////////////////////////////////////


using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;

namespace CimSyntaxGen
{
    internal class FileManager
    {
        private static string parentDirPath = null;
        private static string userDirPath = null;

        private static string CreateUserPath()
        {
            string path = @"%AppData%" + Constants.CIMSYNTAXGEN_USER_PATH;
            return Environment.ExpandEnvironmentVariables(path);
        }

        private static string CreateParentDirPath()
        {
            string path = @"%AppData%" + Constants.CIMSYNTAXGEN_RES_PATH;
            return Environment.ExpandEnvironmentVariables(path);
        }

        public static string GetUserDirPath()
        {
            if (userDirPath == null)
            {
                userDirPath = CreateUserPath();
            }
            return userDirPath;
        }

        public static string GetParentDirPath()
        {
            if(parentDirPath == null)
            {
                parentDirPath = CreateParentDirPath();
            }
            return parentDirPath;
        }

        public static void CreateParentDirectory()
        {
            parentDirPath = CreateParentDirPath();
            Directory.CreateDirectory(parentDirPath);
        }
        
        // Creates a subdirectory directly under the parent directory
        public static void CreateSubDirectory(string subDir)
        {
            string pathString = CreateParentDirPath();
            if(!subDir.StartsWith("\\"))
            {
                subDir = "\\" + subDir;
            }
            Directory.CreateDirectory(pathString + subDir);
        }

        public static Bitmap GetImageByName(string packagePathWithDot, string imageNameWithExtension)
        {
            Assembly myAssembly = Assembly.GetExecutingAssembly();
            Stream stream = myAssembly.GetManifestResourceStream(packagePathWithDot + imageNameWithExtension);
            if (stream != null)
            {
                return new Bitmap(stream);
            }
            return null;
        }

        public static string GetTextByName(string packagePathWithDot, string textFileNameWithExtension)
        {
            Assembly myAssembly = Assembly.GetExecutingAssembly();
            Stream stream = myAssembly.GetManifestResourceStream(packagePathWithDot + textFileNameWithExtension);
            if (stream != null)
            {
                string content;
                using (StreamReader reader = new StreamReader(stream))
                {
                    content = reader.ReadToEnd();
                }
                return content;
            }
            return null;
        }

        public static void CopyStream(Stream stream, string destPath)
        {
            using (var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fileStream);
            }
        }

    }
}
