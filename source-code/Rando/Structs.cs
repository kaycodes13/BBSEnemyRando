namespace Randomize.Rando;

internal record struct Boss(string Id, BossStrength Strength);

internal static class BossExt {
	public static List<string> ToIds(
		this List<Boss> bosses,
		BossStrength maxStrength = (BossStrength)99
	) => [..
		bosses.Where(x => x.Strength <= maxStrength).Select(x => x.Id)
	];
}
