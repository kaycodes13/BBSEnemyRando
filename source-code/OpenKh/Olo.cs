using System.Collections;
using System.Reflection;

namespace Randomize.OpenKh;

internal class Olo {

	const string
		NAMESPACE = "OpenKh.Bbs",
		DLL_NAME = $"{NAMESPACE}.dll",
		OLO_TYPENAME = $"{NAMESPACE}.Olo",
		HEADER_TYPENAME = $"{OLO_TYPENAME}+Header",
		OBJNAME_TYPENAME = $"{OLO_TYPENAME}+ObjectName";

	static readonly Assembly
		asm = Assembly.LoadFrom(Path.Combine(Locations.OpenKh.FullName, DLL_NAME));
	static readonly Type
		oloType = asm.GetType(OLO_TYPENAME)!,
		headerType = asm.GetType(HEADER_TYPENAME)!,
		objNameType = asm.GetType(OBJNAME_TYPENAME)!;
	static readonly MethodInfo
		olo_Read = oloType.GetMethod("Read", ReflectionUtil.FLAGS_PUBLIC_STATIC)!,
		olo_Write = oloType.GetMethod("Write", ReflectionUtil.FLAGS_PUBLIC_STATIC)!;
	static readonly FieldInfo
		olo_header = oloType.GetField("header")!,
		olo_ObjectList = oloType.GetField("ObjectList")!;
	static readonly PropertyInfo
		header_Flag = headerType.GetProperty("Flag")!,
		objName_Name = objNameType.GetProperty("Name")!;

	object? innerOlo;

	public static Olo Read(Stream stream) =>
		new() { innerOlo = olo_Read.Invoke(null, [stream])! };
	public static void Write(Stream stream, Olo olo) =>
		olo_Write.Invoke(null, [stream, olo.innerOlo]);

	public bool HasEnemies() {
		object header = olo_header.GetValue(innerOlo)!;
		ushort flag = (ushort)header_Flag.GetValue(header)!;
		const int position = 0;

		int bit = flag & 1 << position;
		return bit != 0;
	}

	public bool ReplaceSpawns(Dictionary<string, string> replacements) {
		if (!HasEnemies())
			return false;

		IList objList = (IList)olo_ObjectList.GetValue(innerOlo)!;
		bool somethingChanged = false;

		List<string> bossIds = [.. Rando.Randomizer.bosses.Select(x => x.Id)];

		foreach (object item in objList) {
			string oldName = (string)objName_Name.GetValue(item)!;

			if (replacements.TryGetValue(oldName, out string? newName)) {
				objName_Name.SetValue(item, newName);
				somethingChanged = true;
			}
		}

		return somethingChanged;
	}

}
