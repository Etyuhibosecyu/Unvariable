using Avalonia.Platform.Storage;

namespace Unvariable.NStar.ViewModels;

public class MainViewModel : ViewModelBase
{
	public static List<FilePickerFileType> NStarFileTypeFiter { get; } = [new("Unvariable code files")
	{
		Patterns = ["*.n-star-alpha"], AppleUniformTypeIdentifiers = ["UTType.Item"],
		MimeTypes = ["multipart/mixed"]
	}];
}
