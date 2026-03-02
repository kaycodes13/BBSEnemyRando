using System.Reflection;

namespace Randomize;

internal static class ReflectionUtil {

	public const BindingFlags
		FLAGS_PUBLIC_STATIC = BindingFlags.Public | BindingFlags.Static;

	public static bool TryParse(Type type, string value, out object? outResult) {
		if (type.IsEnum)
			return Enum.TryParse(type, value, ignoreCase: true, out outResult);

		outResult = null;

		if (!type.IsParsable())
			return false;

		MethodInfo? tryParse = type.GetMethod(
			"TryParse", FLAGS_PUBLIC_STATIC,
			[typeof(string), type.MakeByRefType()]
		);
		if (tryParse == null)
			return false;

		object?[] args = [value, outResult];
		object? result = tryParse.Invoke(null, args);

		if (result is bool didParse && didParse) {
			outResult = args[1];
			return true;
		}
		return false;
	}

	private static bool IsParsable(this Type type) =>
		type.GetInterfaces()
			.Any(x =>
				x.IsGenericType
				&& x.GetGenericTypeDefinition() == typeof(IParsable<>)
			);

}
