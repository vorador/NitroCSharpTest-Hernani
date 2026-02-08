using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;

namespace NitroCSharpTest.Tests;

[TestFixture]
public class FileTests
{
    private string _tempFile;

    [SetUp]
    public void Setup()
    {
        _tempFile = Path.GetTempFileName();
    }

    [TearDown]
    public void TearDown()
    {
        if (!File.Exists(_tempFile))
            return;
        
        if (OperatingSystem.IsWindows())
            SetWindowsReadAccess(_tempFile, true);
        else if (OperatingSystem.IsLinux())
            File.SetUnixFileMode(_tempFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            
        File.Delete(_tempFile);
    }

    [Test(Description = "When RectangleReader gets a file that doesn't exists, a RectangleIoException is thrown")]
    public void WhenGivenFileDoesNotExistsThenThrowsRectangleIoException()
    {
        string nonExistentFile = Path.GetRandomFileName();
        var reader = new RectangleReader();
        
        Assert.ThrowsAsync<RectangleIoException>(async () =>
        {
            await reader.GetFromFileAsync(nonExistentFile, 10).ToListAsync();
        });
    }

    [Test(Description = "When RectangleReader gets a file without the proper permissions, a RectangleIoException is thrown")]
    public void WhenGivenFileHasNoPermissionsThenThrowsRectangleIoException()
    {
        File.WriteAllText(_tempFile, "{ \"rects\": [] }");
        
        if (OperatingSystem.IsWindows())
            SetWindowsReadAccess(_tempFile, false);
        else if (OperatingSystem.IsLinux())
            File.SetUnixFileMode(_tempFile, UnixFileMode.None);
        else
            Assert.Ignore("Unsupported OS for permission testing."); //Couldn't test others

        var reader = new RectangleReader();
        var rectangles = reader.GetFromFileAsync(_tempFile, 10);
        
        Assert.ThrowsAsync<RectangleIoException>(async () => await rectangles.ToListAsync());
    }
    
    [Test(Description = "When RectangleReader gets a garbage file, a RectangleParseException is thrown")]
    public void WhenGivenFileHasGarbageThenThrowsRectangleParseException()
    {
        byte[] garbage = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52];
        File.WriteAllBytes(_tempFile, garbage);

        var reader = new RectangleReader();
        var rectangles = reader.GetFromFileAsync(_tempFile, 10);
        
        Assert.ThrowsAsync<RectangleParseException>(async () => await rectangles.ToListAsync());
    }

    [SupportedOSPlatform("windows")]
    private static void SetWindowsReadAccess(string path, bool allowRead)
    {
        var fileInfo = new FileInfo(path);
        FileSecurity security = fileInfo.GetAccessControl();
        SecurityIdentifier currentUser = WindowsIdentity.GetCurrent().User;

        var accessRule = new FileSystemAccessRule(
            currentUser,
            FileSystemRights.Read,
            allowRead ? AccessControlType.Allow : AccessControlType.Deny);

        if (!allowRead)
            security.AddAccessRule(accessRule);
        else
            security.RemoveAccessRule(accessRule);

        fileInfo.SetAccessControl(security);
    }
}