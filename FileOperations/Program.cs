

namespace MenuFileOperations
{
    class CustomFileOperations
    {
        static string filePath;
        static string fileName;

        public static void GetFileInfo()
        {
            Console.Write("\nPlease Enter the file Path: ");
            filePath = Console.ReadLine();

            Console.Write("Please Enter the file Name: ");
            fileName = Console.ReadLine();

            filePath = filePath + "//" + fileName;
        }

        public static void CreateFile()
        {
            using (FileStream fs = File.Create(filePath)) { }

            Console.WriteLine("\nFile Created Successfully!");
        }

        public static async void ReadFileDataAsync()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamReader readText = new StreamReader(filePath))
                    {
                        string content = await readText.ReadToEndAsync();

                        Console.WriteLine("\n{0} Content:\n{1}", fileName, content);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nInvalid File Path: ");
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("File Does Not Exists");
            }
        }

        public static async void WriteIntoFileAsync()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(filePath))
                    {
                        string content;
                        Console.WriteLine("\nPlease Enter the Content:");
                        content = Console.ReadLine();

                        await sw.WriteAsync(content);

                        Console.WriteLine("\nContent Written Into The File Successfully!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nInvalid File Path: ");
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("File Does Not Exists");
            }
        }


        public static void AppendIntoFile()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamWriter sw = File.AppendText(filePath))
                    {
                        string content;
                        Console.WriteLine("\nPlease Enter The Content to Append Into The File:");
                        content = Console.ReadLine();

                        sw.Write(content);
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
                Console.WriteLine("File Does Not Exists");
            }
        }

        public static void RemoveFile()
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine("\nFile Removed Successfully!");
            }
            else
            {
                Console.WriteLine("File Does Not Exists");
            }
        }
    }

    class CustomErrorHandling
    {
        public static void methodErrorHandler(Action action, string message)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n{0}:", message);
                Console.WriteLine(ex.Message);
            }
        }
    }

    class Program
    {
        public static async Task Main()
        {
            int userChoice;

            do
            {
                Console.Write("\nChoose The Option: \n1. Create\n2. Read\n3. Write\n4. Append\n5. Remove\n6. Append And Read\n7. Write And Read\n8. Exit\n\nPlease Enter your Choice: ");

                bool validChoice = Int32.TryParse(Console.ReadLine(), out userChoice);

                if (validChoice)
                {
                    switch (userChoice)
                    {
                        case 1:
                            CustomFileOperations.GetFileInfo();
                            CustomErrorHandling.methodErrorHandler(CustomFileOperations.CreateFile, "Invalid File Path");
                            break;
                        case 2:
                            CustomFileOperations.GetFileInfo();
                            CustomFileOperations.ReadFileDataAsync();
                            break;
                        case 3:
                            CustomFileOperations.GetFileInfo();
                            CustomFileOperations.WriteIntoFileAsync();
                            break;
                        case 4:
                            CustomFileOperations.GetFileInfo();
                            CustomErrorHandling.methodErrorHandler(CustomFileOperations.AppendIntoFile, "Invalid File Path");
                            break;
                        case 5:
                            CustomFileOperations.GetFileInfo();
                            CustomErrorHandling.methodErrorHandler(CustomFileOperations.RemoveFile, "Invalid File Path");
                            break;
                        case 6:
                            CustomFileOperations.GetFileInfo();
                            CustomErrorHandling.methodErrorHandler(CustomFileOperations.AppendIntoFile, "Invalid File Path");
                            CustomFileOperations.ReadFileDataAsync();
                            break;
                        case 7:
                            CustomFileOperations.GetFileInfo();
                            CustomFileOperations.WriteIntoFileAsync();
                            CustomFileOperations.ReadFileDataAsync();
                            break;
                        case 8:
                            break;

                        default:
                            Console.WriteLine("Please Enter Valid Choice");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Please Enter Valid Choice");
                }

            } while (userChoice != 5);
        }
    }
}


