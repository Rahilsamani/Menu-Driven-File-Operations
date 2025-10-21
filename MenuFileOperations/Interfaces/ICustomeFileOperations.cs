
namespace MenuFileOperations.Interfaces
{
    /// <summary>
    /// This interface consist of methods of CustomFileOperations Class
    /// </summary>
 
    interface ICustomFileOperations
    {
        void ReadFileData() { }

        void AppendIntoFile() { }

        void CopyFile() { }

        void RenameFile() { }

        void GetFileInfo() { }

        void CreateFile() { }

        void DeleteFile() { }

        void MoveFile() { }

        void GetSrcDestDetails() { }

    }
}

