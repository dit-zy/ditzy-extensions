using Microsoft.FSharp.Linq.QueryRunExtensions;

namespace DitzyExtensions.Testing {
	internal static class Utils {
		#region to int

		public static unsafe int BitsToInt(this uint value) {
			return *(int*)(&value) ^ (1 << 31);
		}

		public static (int high, int low) BitsToInt(this long value) {
			return value.BitsToULong().BitsToInt();
		}

		public static (int high, int low) BitsToInt(this ulong value) {
			var hl = value.BitsToUInt();
			return (hl.high.BitsToInt(), hl.low.BitsToInt());
		}

		public static unsafe int BitsToInt(this float value) {
			var i = *(int*)(&value);
			return i < 0 ? (i ^ 0x7FFFFFFF) : i;
		}

		public static unsafe uint BitsToUInt(this int value) {
			return *(uint*)(&value) ^ (1U << 31);
		}

		public static (uint high, uint low) BitsToUInt(this long value) {
			return value.BitsToULong().BitsToUInt();
		}

		public static (uint high, uint low) BitsToUInt(this ulong value) {
			return ((uint)(value >> 32), (uint)(value & ((1UL << 32) - 1UL)));
		}

		#endregion

		#region to long

		public static long BitsToLong(this (int high, int low) value) {
			return value.BitsToULong().BitsToLong();
		}

		public static unsafe long BitsToLong(this ulong value) {
			return *(long*)(&value) ^ (1L << 63);
		}

		public static unsafe long BitsToLong(this double value) {
			var l = *(long*)(&value);
			return l < 0 ? (l ^ 0x7FFFFFFFFFFFFFFFL) : l;
		}

		public static ulong BitsToULong(this (int high, int low) value) {
			return (value.high.BitsToUInt(), value.low.BitsToUInt()).BitsToULong();
		}

		public static ulong BitsToULong(this (uint high, uint low) value) {
			return (((ulong)value.high) << 32) | value.low;
		}

		public static unsafe ulong BitsToULong(this long value) {
			return *(ulong*)(&value) ^ (1UL << 63);
		}

		public static unsafe ulong BitsToULong(this double value) {
			return *(ulong*)(&value);
		}

		#endregion

		#region to float

		public static unsafe float BitsToFloat(this int value) {
			value = value < 0 ? (value ^ 0x7FFFFFFF) : value;
			var f = *(float*)(&value);
			return f;
		}

		public static float BitsToFloat(this uint value) {
			return value.BitsToInt().BitsToFloat();
		}

		public static unsafe double BitsToDouble(this long value) {
			value = value < 0 ? (value ^ 0x7FFFFFFFFFFFFFFFL) : value;
			return *(double*)(&value);
		}

		public static double BitsToDouble(this ulong value) {
			return value.BitsToLong().BitsToDouble();
		}

		#endregion
	}
}
