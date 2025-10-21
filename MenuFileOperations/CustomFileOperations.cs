
using System.Configuration;

using MenuFileOperations.Interfaces;

namespace MenuFileOperations
{
    /// <summary>
    /// Class used to do the file operations. It consist of read, write, append, rename, move and copy methods.
    /// </summary>
    class CustomFileOperations : ICustomFileOperations
    {
        private static string? filePath;
        private static string? fileName;
        private static string? sourcePath;
        private static string? sourceFileName;
        private static string? destinationPath;

        private static readonly string? configFilePath = ConfigurationManager.AppSettings["filePath"];
        private static readonly string? configFileName = ConfigurationManager.AppSettings["fileName"];

        /// <summary>
        /// This method takes file path, file name as input from user
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void GetFileInfo()
        {
            Console.Write("\nPlease Enter the file Path: ");
            filePath = Console.ReadLine();

            Console.Write("Please Enter the file Name: ");
            fileName = Console.ReadLine();

            filePath = filePath + "//" + fileName;
        }
        #endregion

    }
}
