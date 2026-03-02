using Randomize.OpenKh;
using System.Reflection;

namespace Randomize.Rando;

/// <summary>
/// Randomizes enemy/boss encounters according the the settings in 
/// </summary>
internal static class Randomizer {

	private static readonly List<string>
		enemies;
	public static readonly List<Boss>
		bosses;

	static Randomizer() {
		Assembly asm = Assembly.GetExecutingAssembly();
		const string path = $"{nameof(Randomize)}.Data";

		using (Stream stream = asm.GetManifestResourceStream($"{path}.enemies.txt")!) {
			using StreamReader reader = new(stream);
			enemies = [];
			while (!reader.EndOfStream)
				enemies.Add(reader.ReadLine()!.Split('\t')[0]);
			enemies = [.. enemies.Where(x => !string.IsNullOrWhiteSpace(x))];
		}

		using (Stream stream = asm.GetManifestResourceStream($"{path}.bosses.txt")!) {
			using StreamReader reader = new(stream);
			bosses = [];
			while (!reader.EndOfStream) {
				string[] line = reader.ReadLine()!.Split('\t');
				if (line.Length <= 0)
					continue;
				bosses.Add(new(
					Id: line[0],
					Strength: Enum.Parse<BossStrength>(line[1])
				));
			}
		}
	}

	/// <summary>
	/// Randomly maps members of <paramref name="originals"/> to members of <paramref name="pool"/>.
	/// </summary>
	private static Dictionary<string, string> Shuffle(
		Random random, List<string> originals, List<string> pool
	) {
		List<string> replacements = [];
		while (replacements.Count < originals.Count) {
			int i = random.Next(0, pool.Count);
			replacements.Add(pool[i]);
		}
		return originals.Zip(replacements, (k, v) => new { k, v })
			.ToDictionary(x => x.k, x => x.v);
	}


	public static void RandomizeOlos(RandoOptions options) {
		List<string>
			enemyPool = [],
			bossPool = [];

		if (options.randomizeEnemies) {
			enemyPool.AddRange(enemies);
			enemyPool.AddRange(bosses.ToIds(options.allowBossesAsEnemies));
		}
		if (options.randomizeBosses)
			bossPool.AddRange(bosses.ToIds(options.maxBossStrength));

		int count = 0;
		Random random = new(options.seed);
		Dictionary<string, string>
			enemyToEtc = Shuffle(random, enemies, enemyPool),
			bossToBoss = Shuffle(random, bossPool, bossPool),
			bossToEnemy = Shuffle(random, bossPool, enemies);

		foreach (var olo in Locations.unpackDir.EnumerateFiles("*.olo", SearchOption.AllDirectories)) {
			Olo contents;
			using (FileStream origStream = File.OpenRead(olo.FullName)) {
				contents = Olo.Read(origStream);
			}

			if (options.enemyRandomizationStyle == EnemyRandoStyle.PerEncounter)
				enemyToEtc = Shuffle(random, enemies, enemyPool);

			Dictionary<string, string> bossToEtc =
				options.allowEnemiesAsBosses && random.Next(0, 10) == 0
				? bossToEnemy : bossToBoss;

			Dictionary<string, string> replacements =
				enemyToEtc.Concat(bossToEtc)
				.Where(x => !string.IsNullOrWhiteSpace(x.Key) && !string.IsNullOrWhiteSpace(x.Value))
				.ToDictionary();

			if (contents.ReplaceSpawns(replacements)) {
				string
					relPath = Path.GetRelativePath(Locations.unpackPath, olo.FullName),
					fullPath = Path.Combine(Locations.randPath, relPath);

				Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
				using FileStream newStream = File.Create(fullPath);
				Olo.Write(newStream, contents);
			}
			Console.Write($"\r{++count} olo's processed");
		}
		Console.WriteLine();
	}
}
