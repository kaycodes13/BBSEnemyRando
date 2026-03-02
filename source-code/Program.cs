using Randomize.OpenKh;
using Randomize.Rando;
using System.Reflection;

namespace Randomize;

internal class Program {

	static void Main(string[] _) {

		Console.WriteLine("Extracting vanilla encounters...");

		if (Locations.unpackDir.GetFileSystemInfos().Length <= 0)
			ArcTool.UnpackOlos();
		else
			Console.WriteLine("Extracted data already exists");


		Console.WriteLine("Reading randomization options...");

		RandoOptions options;

		FileInfo configFile = new(Path.Combine(Locations.Exe.FullName, "config.yml"));
		if (!configFile.Exists) {
			Console.WriteLine($"No config.yml found; creating default config at {configFile}");
			using Stream fileStream = File.OpenWrite(configFile.FullName);
			using Stream defaultStream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"{nameof(Randomize)}.Data.config.yml")!;
			defaultStream.CopyTo(fileStream);
			defaultStream.Position = 0;
			options = RandoOptions.ParseFile(defaultStream);
		}
		else {
			using Stream stream = File.OpenRead(configFile.FullName);
			options = RandoOptions.ParseFile(stream);
		}

		Console.WriteLine($"\nOptions:\n{options}");


		Console.WriteLine("Creating randomized encounters...");
		Randomizer.RandomizeOlos(options);


		Console.WriteLine("Creating mod.yml...");

		using (FileStream ymlStream = File.Create(Path.Combine(Locations.Exe.FullName, "mod.yml"))) {
			using StreamWriter writer = new(ymlStream);
			writer.WriteLine(
				$"title: BBS Enemy/Boss Rando - Seed {options.seed}\n" +
				$"originalAuthor: kaycodes13\n" +
				$"description: An enemy and boss randomizer for Birth by Sleep. To use, navigate to the mod's folder, edit config.yml to your liking, run Randomize.exe, and then Build and Run in the Mod Manager.\n" +
				$"assets:");

			var randomizedArcs =
				from olo in Locations.randDir.EnumerateFiles("*.olo", SearchOption.AllDirectories)
				group olo by olo.DirectoryName! into g
				select new { fullPath = g.Key, olos = g.ToList() };

			foreach(var arc in randomizedArcs) {
				string arcPath = Path.GetRelativePath(Locations.Exe.FullName, arc.fullPath);
				writer.WriteLine(
					$"- name: {arcPath}\n" +
					$"  method: bbsarc\n" +
					$"  source:");

				foreach (var olo in arc.olos) {
					string oloPath = Path.GetRelativePath(Locations.Exe.FullName, olo.FullName);
					writer.WriteLine(
						$"  - name: {olo.Name}\n" +
						$"    method: copy\n" +
						$"    source:\n" +
						$"    - name: {oloPath}");
				}
			}
		}

		Console.WriteLine("Done! Press ESC to exit.");
		while (!(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)) {
			// wait
		}
	}

}
