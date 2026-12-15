/*
 SPDX-License-Identifier: MIT

 Copyright 2025 ditzy

 Use of this source code is governed by an MIT-style
 license that can be found in the LICENSE file or at
 https://opensource.org/licenses/MIT.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DitzyExtensions.Collection;
using DitzyExtensions.Functional;

namespace DitzyExtensions {
	public static class StringExtensions {
		public static string AsLower(this string str) =>
			str.ToLowerInvariant();

		public static string AsUpper(this string str) =>
			str.ToUpperInvariant();

		public static bool IsEmpty(this string str) => string.IsNullOrEmpty(str);

		public static bool IsNotEmpty(this string str) => !str.IsEmpty();

		public static bool IsBlank(this string str) => string.IsNullOrWhiteSpace(str);

		public static bool IsNotBlank(this string str) => !str.IsBlank();

#if NET6_0_OR_GREATER
		public static string Join(this IEnumerable<string> source, string? separator) =>
#else
		public static string Join(this IEnumerable<string> source, string separator) =>
#endif
			string.Join(separator, source);

#if NET6_0_OR_GREATER
		public static string Join(this IEnumerable<char> source, string? separator) =>
#else
		public static string Join(this IEnumerable<char> source, string separator) =>
#endif
			string.Join(separator, source);

#if NET6_0_OR_GREATER
		public static string Join<T>(this IEnumerable<T> source, string? separator, Func<T, string> transform) =>
#else
		public static string Join<T>(this IEnumerable<T> source, string separator, Func<T, string> transform) =>
#endif
			string.Join(separator, source.Select(transform));

#if NET6_0_OR_GREATER
		public static string Join<T>(this IEnumerable<T> source, string? separator, Func<T, char> transform) =>
#else
		public static string Join<T>(this IEnumerable<T> source, string separator, Func<T, char> transform) =>
#endif
			string.Join(separator, source.Select(transform));

		public static string Indent(this string str, int level, int indentSize = 4, string indentString = " ") =>
			new StringBuilder()
				.Append(
					indentString
						.Repeat(indentSize)
						.Join(null)
						.Repeat(level)
						.Join(null)
				)
				.Append(str)
				.ToString();

		public static string IndentLines(
			this string str,
			int level,
			int indentSize = 4,
			string indentString = " ",
			string newlineString = "\n"
		) =>
			str
				.Split(new string[]{newlineString}, StringSplitOptions.None)
				.Select(line => line.Indent(level, indentSize, indentString))
				.Join(newlineString);
	}
}
