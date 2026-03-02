using System.Reflection;
using System.Text;

namespace Randomize.Rando;

internal class RandoOptions {
	public int seed = -1;

	public bool randomizeEnemies = false;
	public EnemyRandoStyle enemyRandomizationStyle = EnemyRandoStyle.PerEncounter;
	public BossStrength allowBossesAsEnemies = BossStrength.None;

	public bool randomizeBosses = false;
	public BossStrength maxBossStrength = BossStrength.None;
	public bool allowEnemiesAsBosses = false;

	public override string ToString() {
		StringBuilder str = new();
		foreach(var fi in GetType().GetFields())
			str.AppendLine($"   {fi.Name}: {fi.GetValue(this)}");
		return str.ToString();
	}

	public static RandoOptions ParseFile(Stream stream) {
		RandoOptions options = new();
		Type opType = typeof(RandoOptions);

		using (StreamReader reader = new(stream)) {
			while (!reader.EndOfStream) {
				string? line = reader.ReadLine()?.Trim();
				if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
					continue;

				string[] splitLine = [.. line.Split(":").Select(x => x.Trim())];
				if (splitLine.Length <= 1)
					continue;

				(string fieldName, string rawValue) = (splitLine[0], splitLine[1]);

				FieldInfo? fi = opType.GetField(fieldName);
				if (fi == null)
					continue;

				if (ReflectionUtil.TryParse(fi.FieldType, rawValue, out object? value))
					fi.SetValue(options, value);
			}
		}
		if (options.seed < 0)
			options.seed = new Random().Next(0, int.MaxValue);
		return options;
	}
}
