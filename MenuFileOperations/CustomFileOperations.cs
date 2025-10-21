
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

        #region WRITE INTO FILE
        /// <summary>
        /// This method writes asynchronously into the config file and then reads the content of the file and prints
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static async Task WriteAndReadFileAsync()
        {
            if (File.Exists(configFilePath))
            {
                await WriteIntoFileAsync();
                await ReadFileData();
            }
            else
            {
                Console.WriteLine("\nConfig File {0} Does Not Exists", configFileName);
            }
        }

        /// <summary>
        /// This method writes asynchronously into the config file
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static async Task WriteIntoFileAsync()
        {
            if (File.Exists(configFilePath))
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(configFilePath))
                    {
                        string? content;
                        Console.WriteLine("\nPlease Enter the Content:");
                        content = Console.ReadLine();

                        await sw.WriteAsync(content);

                        Console.WriteLine("\nContent Written Into The File Successfully!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nInvalid Path:");
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("\nConfig File {0} Does Not Exists", configFileName);
            }
        }

        #endregion

        #region APPEND INTO FILE
        /// <summary>
        /// This method appends into the config file and then reads the content of the file and prints
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static async Task AppendAndReadFileAsync()
        {
            if (File.Exists(configFilePath))
            {
                AppendIntoFile();
                await ReadFileData();
            }
            else
            {
                Console.WriteLine("\nConfig File {0} Does Not Exists", configFileName);
            }
        }

        /// <summary>
        /// This method appends into the config file
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void AppendIntoFile()
        {
            if (File.Exists(configFilePath))
            {
                try
                {
                    using (StreamWriter sw = File.AppendText(configFilePath))
                    {
                        string? content;
                        Console.WriteLine("\nPlease Enter The Content to Append Into The File:");
                        content = Console.ReadLine();

                        sw.Write(" " + content);
                    }
                    Console.WriteLine("\nContent Appended Into The File Successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nInvalid File Path: ");
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("\nConfig File {0} Does Not Exists", configFileName);
            }
        }
        #endregion

        #region READ FROM FILE
        /// <summary>
        /// This method reads the config file and then prints content
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static async Task ReadFileData()
        {
            if (File.Exists(configFilePath))
            {
                try
                {
                    using (StreamReader readText = new StreamReader(configFilePath))
                    {
                        string content = await readText.ReadToEndAsync();

                        if (string.IsNullOrEmpty(content))
                        {
                            Console.WriteLine("\n" + configFileName + " file is Empty");
                        }
                        else
                        {
                            Console.WriteLine("\n{0} Content:\n{1}", configFileName, content);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nInvalid Path:");
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("\nConfig File {0} Does Not Exists", configFileName);
            }
        }
        #endregion

        #region GET DETAILS
        /// <summary>
        /// This method takes source path, source file name and destination path as input from user
        /// </summary>
        /// <returns>It returns nothing</returns>
        private static void GetSrcDestDetails()
        {
            Console.Write("\nPlease Enter Source Path: ");
            sourcePath = Console.ReadLine();

            Console.Write("Please Enter Source File Name: ");
            sourceFileName = Console.ReadLine();

            Console.Write("Please Enter Destination Path: ");
            destinationPath = Console.ReadLine();

            sourcePath = sourcePath + "//" + sourceFileName;
            destinationPath = destinationPath + "//" + sourceFileName;
        }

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

        #region COPYFILE
        /// <summary>
        /// This method copies file from source to destination, user enters source path, file name, destination path
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void CopyFile()
        {
            GetSrcDestDetails();

            if (File.Exists(sourcePath))
            {
                try
                {
                    File.Copy(sourcePath, destinationPath ?? "");
                    Console.WriteLine("\nFile Copied Successfully!!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please Enter Valid Path");
                }
            }
            else
            {
                Console.WriteLine("Invalid Path");
            }
        }
        #endregion

        #region RENAME FILE
        /// <summary>
        /// This method renames the file. user enters file path, file name, new file name
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void RenameFile()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    Console.Write("Please Enter New File Name: ");
                    string? newName = Console.ReadLine();

                    Microsoft.VisualBasic.FileIO.FileSystem.RenameFile(filePath, newName ?? "");

                    Console.WriteLine("\nFile Renamed Successfully\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please Enter Valid Path");
                }
            }
            else
            {
                Console.WriteLine("File Path Not Exists");
            }

        }
        #endregion

        #region CREATE FILE
        /// <summary>
        /// This method creates new file. user enters file path and file name
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void CreateFile()
        {
            if (!File.Exists(filePath))
            {
                try
                {
                    using (FileStream fs = File.Create(filePath ?? "")) { }
                    Console.WriteLine("\nFile Created Successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please Enter Valid Path");
                }
            }
            else
            {
                Console.WriteLine("\n" + fileName + " Already Exists in the directory");
            }
        }
        #endregion

        #region DELETE FILE
        /// <summary>
        /// This method deletes the file. user enters file path and file name
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void DeleteFile()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                    Console.WriteLine("\nFile Removed Successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please Enter Valid Path");
                }
            }
            else
            {
                Console.WriteLine("\nFile Does Not Exists");
            }
        }
        #endregion

        #region MOVE FILE
        /// <summary>
        /// This method moves the file from source to destination. user enters source path, source file name, destination path
        /// </summary>
        /// <returns>It returns nothing</returns>
        public static void MoveFile()
        {
            GetSrcDestDetails();

            if (File.Exists(sourcePath))
            {
                try
                {
                    File.Move(sourcePath, destinationPath ?? "");
                    Console.WriteLine("\nFile Moved Successfully!!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please Enter Valid Path");
                }
            }
            else
            {
                Console.WriteLine("Invalid Path");
            }
        }
        #endregion

    }
}
