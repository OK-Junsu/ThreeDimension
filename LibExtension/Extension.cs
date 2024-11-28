using System.ComponentModel;
using System.Reflection;
using System.Security.Principal;
using System.Xml.Linq;

namespace Utility.LibExtension
{
    public static class Extension
    {
        private class UnknownDescriptionException : Exception { }
        private static readonly string msgUnknownDiscriptionError = "Unknown Description Error";
        private static string GetDescriptionMessage(dynamic t, string name)
        {
            try
            {
                var descriptionAttributes = t.GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (descriptionAttributes?.Length > 0)
                {
                    return (descriptionAttributes[0] as DescriptionAttribute).Description;
                }
            }
            catch { }
            return name ?? throw new UnknownDescriptionException();
        }
        public static string GetDescription<T>(this T t) where T : class
        {
            try
            {
                if (t is PropertyInfo prop)
                {
                    return GetDescriptionMessage(prop, prop.Name);
                }

                var info = t.GetType();
                var name = info.Name;
                return GetDescriptionMessage(info, name);
            }
            catch
            {
                return msgUnknownDiscriptionError;
            }
        }
        public static string GetDescription(this Type type, string name)
        {
			var info = type.GetMember(name)[0];
			return GetDescriptionMessage(info, name);
		}
		public static string GetDescription<T>(this T t, string name) where T : class
        {
            try
            {
                if (t is PropertyInfo prop)
                {
                    return GetDescriptionMessage(prop, name);
                }

                var info = t.GetType().GetMember(name)[0];
                return GetDescriptionMessage(info, name);
            }
            catch
            {
                return msgUnknownDiscriptionError;
            }
        }
        public static string GetDescription(this Enum t)
        {
            try
            {
                var name = t.ToString();
                var info = t.GetType().GetMember(name)[0];
                return GetDescriptionMessage(info, name);
            }
            catch
            {
                return msgUnknownDiscriptionError;
            }
		}

		public static List<T> GetValueList<T>(this T t)
		{
			if (t is null) return new List<T>();
			var enumValues = Enum.GetValues(t.GetType());

			return (
				from T enumValue in enumValues
				select enumValue).ToList();
		}

		private static EnumAbleValueAttribute GetAbleValuesAttr(Enum t, string name)
        {
            if (t is null) return null;
            var attr = t.GetType().GetMember(name)[0].GetCustomAttributes(typeof(EnumAbleValueAttribute), false);
            if (attr?.Length > 0)
            {
                return (attr[0] as EnumAbleValueAttribute);
            }
            return null;
        }

        public static List<EnumerationMember> GetValues(this Enum t)
        {
			var enumValues = Enum.GetValues(t.GetType());

            return (
                from Enum enumValue in enumValues
                select new EnumerationMember
                {
                    Value = enumValue,
                    Description = enumValue.GetDescription(),
                }).ToList();
        }
		public static T GetValue<T>(this T t, string str) where T : Enum
        {
            if(str is null) { return default; }
            else { str = str.ToLower(); }

			_ = double.TryParse(str, out var num);
			foreach (var item in GetValues(t))
			{
				var attr = GetAbleValuesAttr(t, item.Value.ToString());
				if (attr?.Contains(str, num) ?? false)
				{
					return (T)item.Value;
				}
			}

			var enumValues = Enum.GetValues(Nullable.GetUnderlyingType(t.GetType()) ?? t.GetType());
			var result = (from Enum enumValue in enumValues
					  where enumValue.ToString().ToLower() == str || enumValue.ToString() == num.ToString()
					  select enumValue).FirstOrDefault();
			if (result != null) return (T)result;

			result = (from Enum enumValue in enumValues
                    where enumValue.GetDescription().ToLower() == str || enumValue.GetDescription() == num.ToString()
                    select enumValue).FirstOrDefault();
            if (result != null) return (T)result;

			result = (from Enum enumValue in enumValues
					  where Convert.ToInt32(enumValue).ToString().ToLower() == str || Convert.ToInt32(enumValue).ToString() == num.ToString()
					  select enumValue).FirstOrDefault();
			if (result != null) return (T)result;

            return (T)(object)null;
        }
        public class EnumerationMember
        {
            public string Description { get; set; }
            public object Value { get; set; }
        }
        public static bool IsNumericType(this object o) => Type.GetTypeCode(o.GetType()) switch
        {
            TypeCode.Byte => true,
            TypeCode.SByte => true,
            TypeCode.UInt16 => true,
            TypeCode.UInt32 => true,
            TypeCode.UInt64 => true,
            TypeCode.Int16 => true,
            TypeCode.Int32 => true,
            TypeCode.Int64 => true,
            TypeCode.Decimal => true,
            TypeCode.Double => true,
            TypeCode.Single => true,
            _ => false,
        };
        public static bool IsIntTypeString(this string o)
        {
            return int.TryParse(o, out _);
        }
        public static bool IsNumericTypeString(this string o)
        {
            return double.TryParse(o, out _);
        }
        public static bool IsNaN(this decimal value) => value == DecimalMath.NaN;
        public static double RoundUp(this double value, double nearest = 1)
            => double.Round(double.Ceiling(value / nearest) * nearest, 11);
        public static double RoundDown(this double value, double nearest = 1)
            => double.Round(double.Floor(value / nearest) * nearest, 11);
        public static double Round(this double value, double nearest = 1)
            => double.Round(double.Round(value / nearest) * nearest, 11);
        public static decimal RoundUp(this decimal value, decimal nearest = 1)
            => decimal.Round(decimal.Ceiling(value / nearest) * nearest, 11);
        public static decimal RoundDown(this decimal value, decimal nearest = 1)
            => decimal.Round(decimal.Floor(value / nearest) * nearest, 11);
        public static decimal Round(this decimal value, decimal nearest = 1)
            => decimal.Round(decimal.Round(value / nearest) * nearest, 11);

        public static bool IsNullOrWhiteSpace(this string value) => string.IsNullOrWhiteSpace(value);
        public static bool IsNullOrEmpty(this string value) => string.IsNullOrEmpty(value);
        public static bool IsNotNullOrWhiteSpace(this string value) => !value.IsNullOrWhiteSpace();
        public static bool IsNotNullOrEmpty(this string value) => !value.IsNullOrEmpty();

		public static double GetValueDouble<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, double defaultValue = 0)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException(nameof(dictionary));
			}
            try
            {
				return dictionary.TryGetValue(key, out var value) ? Convert.ToDouble(value) : defaultValue;
			}
            catch
            {
                return defaultValue;
            }
		}
	}
}
