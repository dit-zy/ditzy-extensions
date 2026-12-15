/*
 SPDX-License-Identifier: MIT

 Copyright 2025 ditzy

 Use of this source code is governed by an MIT-style
 license that can be found in the LICENSE file or at
 https://opensource.org/licenses/MIT.
 */

using System;
using System.Text;
using DitzyExtensions.Testing.FsCheck;
using FluentAssertions;
using FsCheck;
using FsCheck.Xunit;
using JetBrains.Annotations;
using Xunit;
using FCU = DitzyExtensions.Testing.FsCheck.FsCheckUtils;

namespace DitzyExtensions.Tests {
	[TestSubject(typeof(StringExtensions))]
	public class StringExtensionsTests {
		[Fact]
		public void Fixed_AsLower() {
			"".AsLower().Should().Be("");
			"simple TEST PhraSe".AsLower().Should().Be("simple test phrase");
		}

		[Property]
		public Property Prop_AsLower() => FCU.ForAll(
			Arbs.String(),
			s => s.AsLower().Should().Be(s.ToLowerInvariant())
		);

		[Fact]
		public void Fixed_AsUpper() {
			"".AsLower().Should().Be("");
			"simple TEST PhraSe".AsUpper().Should().Be("SIMPLE TEST PHRASE");
		}

		[Property]
		public Property Prop_AsUpper() => FCU.ForAll(
			Arbs.String(),
			s => s.AsUpper().Should().Be(s.ToUpperInvariant())
		);

		[Fact]
		public void Fixed_Join_String() {
			Array.Empty<string>().Join(null).Should().Be("");
			Array.Empty<string>().Join("-|").Should().Be("");
			new[] { "one", "tWo", "OwO" }.Join(null).Should().Be("onetWoOwO");
			new[] { "one", "tWo", "OwO" }.Join("-|").Should().Be("one-|tWo-|OwO");
		}

		[Property]
		public Property Prop_Join_String() => FCU.ForAll(
			Arbs.String().ListOf(),
			Arbs.String(),
			(ls, sep) => {
				var expected = new StringBuilder();
				for (var i = 0; i < ls.Count; i++) {
					expected.Append(ls[i]);
					if (i != ls.Count - 1) expected.Append(sep);
				}

				ls.Join(sep).Should().Be(expected.ToString());
			}
		);

		[Fact]
		public void Fixed_Join_Char() {
			Array.Empty<char>().Join(null).Should().Be("");
			Array.Empty<char>().Join("-|").Should().Be("");
			"OwO".ToCharArray().Join(null).Should().Be("OwO");
			"OwO".ToCharArray().Join("-|").Should().Be("O-|w-|O");
		}

		[Property]
		public Property Prop_Join_Char() => FCU.ForAll(
			Arbs.Char().ListOf(),
			Arbs.String(),
			(ls, sep) => {
				var expected = new StringBuilder();
				for (var i = 0; i < ls.Count; i++) {
					expected.Append(ls[i]);
					if (i != ls.Count - 1) expected.Append(sep);
				}

				ls.Join(sep).Should().Be(expected.ToString());
			}
		);

		[Fact]
		public void Fixed_Join_Transform_String() {
			Array.Empty<int>().Join(null, x => x.ToString()).Should().Be("");
			Array.Empty<float>().Join("-|", x => x.ToString()).Should().Be("");
			new[] { 4, 5, 2 }.Join(null, x => (x + 1).ToString()).Should().Be("563");
			new[] { TestEnum.S, TestEnum.P, TestEnum.R, TestEnum.Q }
				.Join("-|", x => x.ToString())
				.Should()
				.Be("S-|P-|R-|Q");
		}

		[Property]
		public Property Prop_Join_Transform_String() => FCU.ForAll(
			Arbs.Int().ListOf(),
			Arbs.String(),
			(ls, sep) => {
				var expected = new StringBuilder();
				for (var i = 0; i < ls.Count; i++) {
					expected.Append(ls[i] + 3);
					if (i != ls.Count - 1) expected.Append(sep);
				}

				ls.Join(sep, x => (x + 3).ToString()).Should().Be(expected.ToString());
			}
		);

		[Fact]
		public void Fixed_Join_Transform_Char() {
			Array.Empty<int>().Join(null, x => x.ToString()[0]).Should().Be("");
			Array.Empty<float>().Join("-|", x => x.ToString()[0]).Should().Be("");
			new[] { 4, 5, 2 }.Join(null, x => (x + 1).ToString()[0]).Should().Be("563");
			new[] { TestEnum.S, TestEnum.P, TestEnum.R, TestEnum.Q }
				.Join("-|", x => x.ToString()[0])
				.Should()
				.Be("S-|P-|R-|Q");
		}

		[Property]
		public Property Prop_Join_Transform_Char() => FCU.ForAll(
			Arbs.Int().ListOf(),
			Arbs.String(),
			(ls, sep) => {
				var expected = new StringBuilder();
				for (var i = 0; i < ls.Count; i++) {
					expected.Append((ls[i] + 3).ToString()[0]);
					if (i != ls.Count - 1) expected.Append(sep);
				}

				ls.Join(sep, x => (x + 3).ToString()[0]).Should().Be(expected.ToString());
			}
		);

		[Fact]
		public void Fixed_IsEmpty_Empty() {
			"".IsEmpty().Should().BeTrue();
		}

		[Fact]
		public void Fixed_IsEmpty_Whitespace() {
			" \n\t".IsEmpty().Should().BeFalse();
		}

		[Property]
		public Property Prop_IsEmpty_NonEmpty() => FCU.ForAll(
			Arbs.NonEmptyString(),
			s => { s.IsEmpty().Should().BeFalse(); }
		);

		[Fact]
		public void Fixed_IsNotEmpty_Empty() {
			"".IsNotEmpty().Should().BeFalse();
		}

		[Fact]
		public void Fixed_IsNotEmpty_Whitespace() {
			" \n\t".IsNotEmpty().Should().BeTrue();
		}

		[Property]
		public Property Prop_IsNotEmpty_NonEmpty() => FCU.ForAll(
			Arbs.NonEmptyString(),
			s => { s.IsNotEmpty().Should().BeTrue(); }
		);

		[Fact]
		public void Fixed_IsBlank_Empty() {
			"".IsBlank().Should().BeTrue();
		}

		[Fact]
		public void Fixed_IsBlank_Whitespace() {
			" \n\t".IsBlank().Should().BeTrue();
		}

		[Fact]
		public void Fixed_IsNotBlank_Empty() {
			"".IsNotBlank().Should().BeFalse();
		}

		[Fact]
		public void Fixed_IsNotBlank_Whitespace() {
			" \n\t".IsNotBlank().Should().BeFalse();
		}

		[Fact]
		public void Fixed_Indent() {
			"".Indent(3, 2, "-|").Should().Be("-|-|-|-|-|-|");
			"OwO".Indent(3, 2, "-|").Should().Be("-|-|-|-|-|-|OwO");
		}

		[Property]
		public Property Prop_Indent() => FCU.ForAll(
			Arbs.Int(0, 8),
			Arbs.Int(0, 8),
			Arbs.String(6),
			Arbs.String(),
			(level, indentSize, indentString, text) => {
				var expected = new StringBuilder();
				for (var i = 0; i < indentSize; i++) {
					expected.Append(indentString);
				}
				var indent = expected.ToString();
				expected.Clear();
				for (var i = 0; i < level; i++) {
					expected.Append(indent);
				}
				expected.Append(text);
				text.Indent(level, indentSize, indentString).Should().Be(expected.ToString());
			}
		);

		[Fact]
		public void Fixed_IndentLines() {
			"".IndentLines(3, 2, "-|", ":3").Should().Be("-|-|-|-|-|-|");
			var actual = ":3OwO:3:3teehee:3UwU".IndentLines(3, 2, "-|", ":3");
			actual.Should().Be("-|-|-|-|-|-|:3-|-|-|-|-|-|OwO:3-|-|-|-|-|-|:3-|-|-|-|-|-|teehee:3-|-|-|-|-|-|UwU");
		}

		[Property]
		public Property Prop_IndentLines() => FCU.ForAll(
			Arbs.Int(0, 8),
			Arbs.Int(0, 8),
			Arbs.String(6),
			Arbs.String().ListOf(),
			Arbs.NonEmptyString(6),
			(level, indentSize, indentString, text, newlineStr) => {
				var expected = new StringBuilder();
				for (var i = 0; i < indentSize; i++) {
					expected.Append(indentString);
				}
				var indent = expected.ToString();
				expected.Clear();
				for (var i = 0; i < level; i++) {
					expected.Append(indent);
				}
				var lineIndent = expected.ToString();
				expected.Clear();
				for (var i = 0; i < text.Count; i++) {
					expected.Append(lineIndent);
					expected.Append(text[i]);
					if (i < text.Count - 1) {
						expected.Append(newlineStr);
					}
				}
				if (expected.Length == 0) {
					expected.Append(lineIndent);
				}
				text.Join(newlineStr).IndentLines(level, indentSize, indentString, newlineStr).Should().Be(expected.ToString());
			}
		);

		private enum TestEnum {
			P,
			Q,
			R,
			S,
		}
	}
}
