using System.Diagnostics;

namespace Randomize.OpenKh;

internal static class ArcTool {

	static readonly string
		arcCommandExe = Locations.OpenKh!.GetFiles("OpenKh.Command.Arc.exe").First().FullName;


	private static int numProcessed;
	private static readonly object _lock = new();

	internal static void UnpackOlos() {
		numProcessed = 0;

		Parallel.ForEach(Locations.sourceDir.EnumerateFiles("*.arc", SearchOption.AllDirectories), arc => {
			string savePathRelative = Path.GetRelativePath(Locations.sourceDir.FullName, arc.FullName);
			string savePath = Path.Combine(Locations.unpackPath, savePathRelative);

			// skip arcs that are already done because this is expensive enough already
			if (Directory.Exists(savePath))
				return;

			// extract arc contents
			Directory.CreateDirectory(savePath);
			Process? proc = Process.Start(new ProcessStartInfo {
				Arguments = $"\"{arc.FullName}\" \"{savePath}\"",
				FileName = arcCommandExe,
				CreateNoWindow = true,
				RedirectStandardOutput = false,
			});
			proc?.WaitForExit();

			// delete non-olo files we don't need
			foreach (var file in Directory.EnumerateFiles(savePath)) {
				if (!Path.GetExtension(file).Equals(".olo", StringComparison.CurrentCultureIgnoreCase))
					File.Delete(file);
			}

			lock (_lock) {
				Console.Write($"\r{++numProcessed} arc's processed");
			}
		});
		Console.WriteLine();

		// Clean up empty arc directories (ones which had no olos)
		DeleteEmptySubdirectories(Locations.unpackPath);
	}

	private static void DeleteEmptySubdirectories(string startPath) {
		foreach(var dir in Directory.GetDirectories(startPath)) {
			DeleteEmptySubdirectories(dir);
			if (Directory.GetFileSystemEntries(dir).Length <= 0)
				Directory.Delete(dir);
		}
	}

}
