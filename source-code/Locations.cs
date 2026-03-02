using System.Reflection;

namespace Randomize;

internal static class Locations {

	/// <summary>
	/// Directory of this program.
	/// </summary>
	public static DirectoryInfo Exe {
		get {
			_exePath ??= new(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!);
			return _exePath;
		}
	}
	static DirectoryInfo? _exePath;

	/// <summary>
	/// Directory where OpenKh's tools are stored. Used to find the extracted game data
	/// and to access its tools/dlls without having to copy them into this project.
	/// </summary>
	public static DirectoryInfo OpenKh {
		get {
			if (_openKhPath == null) {
				DirectoryInfo? here = Exe.Parent;
				while (here?.Exists ?? false) {
					if (here.GetFiles("*.dll").Any(x => x.Name.StartsWith("OpenKh")))
						break;
					here = here.Parent;
				}
				if (here == null) {
					Console.Error.WriteLine("Failed to locate OpenKh dlls.");
					Environment.Exit(1);
				}
				_openKhPath = here;
			}
			return _openKhPath;
		}
	}
	static DirectoryInfo? _openKhPath;

	/// <summary>
	/// Directory where OpenKh's Mod Manager stores extracted game data for BBS.
	/// </summary>
	public static DirectoryInfo ExtractedBBSData {
		get {
			if (_dataPath == null) {
				FileInfo? configYml = OpenKh?.GetFiles("mods-manager.yml").FirstOrDefault();
				if (configYml == null) {
					Console.Error.WriteLine("Failed to locate ModsManager settings.");
					Environment.Exit(1);
				}

				string? dataPath = null;
				bool bbsIsExtracted = false;

				using (StreamReader sr = new(configYml.FullName)) {
					string? line = sr.ReadLine();
					while (line != null) {
						if (line.StartsWith("gamesToExtract")) {
							string? subline = sr.ReadLine();
							while (subline != null && subline.StartsWith('-')) {
								if (subline.EndsWith("bbs")) {
									bbsIsExtracted = true;
									break;
								}
								subline = sr.ReadLine();
							}
						}
						if (line.StartsWith("gameDataPath"))
							dataPath = line.Split(": ")[1];
						line = sr.ReadLine();
					}
				}

				if (dataPath == null) {
					Console.Error.WriteLine("Failed to read path of extracted game data; please run the ModsManager wizard and extract game data for BBS.");
					Environment.Exit(1);
				}
				if (!bbsIsExtracted) {
					Console.Error.WriteLine("Failed to locate extracted game data; please run the ModsManager wizard and extract game data for BBS.");
					Environment.Exit(1);
				}

				_dataPath = new(Path.Combine(dataPath, "bbs"));
			}

			return _dataPath;
		}
	}
	static DirectoryInfo? _dataPath;


	public static readonly string
		sourcePathRelative = Path.Combine("arc", "preset"),
		sourcePath = Path.Combine(ExtractedBBSData!.FullName, sourcePathRelative);
	public static readonly DirectoryInfo
		sourceDir = new(sourcePath);


	public static readonly string
		unpackPathRelative = "resources",
		unpackPath = Path.Combine(Exe.FullName, unpackPathRelative);
	public static readonly DirectoryInfo
		unpackDir = Directory.CreateDirectory(unpackPath);


	public static readonly string
		randPath = Path.Combine(Exe.FullName, sourcePathRelative);
	public static readonly DirectoryInfo
		randDir = Directory.CreateDirectory(randPath);
}
