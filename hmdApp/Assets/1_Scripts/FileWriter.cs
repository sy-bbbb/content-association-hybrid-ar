using System;
using System.IO;
using System.Threading.Tasks;
#if WINDOWS_UWP
using Windows.Storage;
#endif

/// <summary>
/// Appends lines to a CSV log file in a per-participant folder.
/// On HoloLens (UWP) the folder is created in the Pictures library; elsewhere in My Documents.
/// </summary>
public class FileWriter
{
    private const string sessionFolderRoot = "LogFiles";

    private StreamWriter writer;
    private string sessionPath;
    private string filePath;

    private FileWriter() { }

    public static async Task<FileWriter> CreateAsync(string participantID, string fileName, string header)
    {
        var fileWriter = new FileWriter();
        await fileWriter.Initialize(participantID, fileName, header);
        return fileWriter;
    }

    private async Task Initialize(string participantID, string fileName, string header)
    {
#if WINDOWS_UWP
        sessionPath = Path.Combine(sessionFolderRoot, participantID);
        StorageFolder sessionParentFolder = await KnownFolders.PicturesLibrary.CreateFolderAsync(sessionPath, CreationCollisionOption.OpenIfExists);
        sessionPath = sessionParentFolder.Path;
#else
        string rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), sessionFolderRoot);
        sessionPath = Path.Combine(rootPath, participantID);
        Directory.CreateDirectory(sessionPath);
        await Task.CompletedTask;
#endif

        filePath = Path.Combine(sessionPath, fileName);
        writer = new StreamWriter(filePath, append: true); // an existing file with the same name is extended, not overwritten
        writer.WriteLine(header);
        writer.AutoFlush = true;
    }

    public void WriteLine(string line)
    {
        writer?.WriteLine(line);
    }

    public void Close()
    {
        writer?.Flush();
        writer?.Close();
        writer?.Dispose();
        writer = null;
    }
}
