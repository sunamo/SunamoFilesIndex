namespace SunamoFilesIndex.Tests;

/// <summary>
/// Tests of the static methods of FileIndex.
/// </summary>
public class FileIndexAggregateTests
{
    /// <summary>
    /// Two indexes keep separate directory lists and their files are found on drive in shared columns.
    /// </summary>
    [Fact]
    public void AggregateAndExistsAcrossIndexes()
    {
        var root = Path.Combine(Path.GetTempPath(), "sunamofilesindex-" + Guid.NewGuid().ToString("N"));
        var first = Path.Combine(root, "first");
        var second = Path.Combine(root, "second");
        Directory.CreateDirectory(Path.Combine(first, "x"));
        Directory.CreateDirectory(Path.Combine(second, "y"));
        File.WriteAllText(Path.Combine(first, "x", "a.txt"), "1");
        File.WriteAllText(Path.Combine(second, "y", "b.txt"), "22");
        try
        {
            var indexes = FileIndex.IndexFolders(new List<string> { first, second });
            var columns = new Dictionary<string, int>();
            var unique = new List<string>();
            foreach (var entry in indexes)
            {
                FileIndex.AggregateFilesFromAllFolders(entry.Key, entry.Value, columns, unique);
            }

            Assert.Equal(new List<string> { Path.Combine("x", "a.txt"), Path.Combine("y", "b.txt") }, unique);
            var table = FileIndex.ExistsFilesOnDrive(indexes, columns);
            Assert.Equal(Path.Combine(first, "x", "a.txt"), table[0, 0]!.Value!.Value);
            Assert.Null(table[0, 1]);
            Assert.Equal(2, table[1, 1]!.Value!.Size);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}
