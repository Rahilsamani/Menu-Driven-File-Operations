
// filestream - deals only in byte, when we have byte data, allows read/write 

// writestream - convert primitive type to byte, when we have to read or write text, allows only write

namespace MenuFileOperations
{
    class Program
    {
        public static async Task Main()
        {
            int userChoice;
            string? userDecision = "Yes";

            do
            {
                Console.Write("\nChoose The Option:\n1. Read From File\n2. Write to File\n3. Append to File\n4. Copy File\n5. Rename File\n6. Create Empty File\n7. Delete File\n8. Move File\n9. Append And Read\n10. Write And Read\n\nPlease Enter Your Choice: ");

                bool validChoice = Int32.TryParse(Console.ReadLine(), out userChoice);

                if (validChoice)
                {
                    switch (userChoice)
                    {
                        case 1:
                            await CustomFileOperations.ReadFileData();
                            break;

                        case 2:
                            await CustomFileOperations.WriteIntoFileAsync();
                            break;

                        case 3:
                            CustomFileOperations.AppendIntoFile();
                            break;

                        case 4:
                            CustomFileOperations.CopyFile();
                            break;

                        case 5:
                            CustomFileOperations.GetFileInfo();
                            CustomFileOperations.RenameFile();
                            break;

                        case 6:
                            CustomFileOperations.GetFileInfo();
                            CustomFileOperations.CreateFile();
                            break;

                        case 7:
                            CustomFileOperations.GetFileInfo();
                            CustomFileOperations.DeleteFile();
                            break;

                        case 8:
                            CustomFileOperations.MoveFile();
                            break;

                        case 9:
                            await CustomFileOperations.AppendAndReadFileAsync();
                            break;

                        case 10:
                            await CustomFileOperations.WriteAndReadFileAsync();
                            break;

                        default:
                            Console.WriteLine("Please Enter Valid Choice");
                            break;
                    }

                    do
                    {
                        Console.WriteLine("\nDo you want to continue - Yes or No?");

                        userDecision = Console.ReadLine()?.ToLower().Trim();

                        if (userDecision != "yes" && userDecision != "no")
                        {
                            Console.WriteLine("\nInvalid Choice, Please Say Yes or No");
                        }

                    } while (userDecision != "yes" && userDecision != "no");

                }
                else
                {
                    Console.WriteLine("Please Enter Valid Choice");
                }

            } while (userDecision == "yes");
        }
    }
}

