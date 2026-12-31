/*
 SPDX-License-Identifier: MIT

 Copyright 2025 ditzy

 Use of this source code is governed by an MIT-style
 license that can be found in the LICENSE file or at
 https://opensource.org/licenses/MIT.
 */

using System;
using System.Collections.Generic;
using DitzyExtensions.Collection;
using DitzyExtensions.Testing.Assertions.Collections;
using DitzyExtensions.Testing.FsCheck;
using FluentAssertions;
using FsCheck;
using FsCheck.Xunit;
using JetBrains.Annotations;
using Xunit;
using Xunit.Abstractions;
using FCU = DitzyExtensions.Testing.FsCheck.FsCheckUtils;
using TupleExtensions = DitzyExtensions.Collection.TupleExtensions;

namespace DitzyExtensions.Tests.Collections {
	[TestSubject(typeof(TupleExtensions))]
	public class ListExtensionsTests {
		private readonly ITestOutputHelper _testOutputHelper;

		public ListExtensionsTests(ITestOutputHelper testOutputHelper) {
			_testOutputHelper = testOutputHelper;
		}

		[Property]
		public Property ForEach() => FCU.ForAll(
			Arbs.Int().ListOf(),
			Arbs.Int(),
			(ls, a) => {
				var expected = GetTestExpected(ls, GetTestAccumulator(a));

				var n = 0;
				ls.ForEach(x => n += a * x);

				n.Should().Be(expected);
			}
		);

		[Property]
		public Property ForEach_Ix() => FCU.ForAll(
			Arbs.Int().ListOf(),
			Arbs.Int(),
			Arbs.Int(),
			(ls, a, b) => {
				var expected = GetTestExpected(ls, GetTestAccumulator_Ix(a, b));

				var n = 0;
				ls.ForEach((x, i) => n += a * x + b * i);

				n.Should().Be(expected);
			}
		);

		[Property]
		public Property SelectWhere() => FCU.ForAll(
			Arbs.Int().ListOf(),
			Arbs.Int(),
			(ls, a) => {
				var expected = new List<int>();
				for (var i = 0; i < ls.Count; i++) {
					if (ls[i] % 2 != 0) continue;
					expected.Add(a * ls[i]);
				}

				ls
					.SelectWhere(x => (x % 2 == 0, a * x))
					.Should()
					.BeEquivalentTo(expected);
			}
		);

		[Property]
		public Property SelectWhere_Ix() => FCU.ForAll(
			Arbs.Int().ListOf(),
			Arbs.Int(),
			Arbs.Int(),
			(ls, a, b) => {
				var expected = new List<int>();
				for (var i = 0; i < ls.Count; i++) {
					if (ls[i] % 2 != 0) continue;
					expected.Add(a * ls[i] + b * i);
				}

				ls
					.SelectWhere((x, i) => (x % 2 == 0, a * x + b * i))
					.Should()
					.BeEquivalentTo(expected);
			}
		);

		[Fact]
		public void FilterNullsFromReferenceAndValueTypes() {
#if N48_S2
			string[] words = { null, "a", null, "b" };
#else
			string?[] words = { null, "a", null, "b" };
#endif
			IEnumerable<string> present = words.WhereNotNull();
			Assert.Equal(new[] { "a", "b" }, present);
			Assert.Equal(new[] { words[0], words[2] }, words.WhereNull());

			int?[] numbers = { 0, null, 1, 0 };
			IEnumerable<int> values = numbers.WhereNotNull();
			Assert.Equal(new[] { 0, 1, 0 }, values);
			Assert.Equal(new int?[] { null }, numbers.WhereNull());
		}

		[Fact]
		public void FilterMembershipPreservesOrderDuplicatesAndCollectionComparer() {
			var source = new[] { "a", "B", "a", "c", "B" };
			var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "A" };
			var included = source.WhereContainedIn(allowed);
			var excluded = source.WhereNotContainedIn(allowed);

			allowed.Add("C");
			Assert.Equal(new[] { "a", "a", "c" }, included);
			Assert.Equal(new[] { "B", "B" }, excluded);
		}

		[Property]
		public Property AsList() => FCU.ForAll(
			Arbs.Int().ListOf(),
			ls => {
				var actual = ls.AsList();

				actual.Should().BeEquivalentTo(ls);
				actual.IsReadOnly.Should().BeTrue();
			}
		);

		[Property]
		public Property AsMutableList() => FCU.ForAll(
			Arbs.Int().ListOf(),
			ls => {
				var actual = ls.AsMutableList();

				actual.Should().BeEquivalentTo(ls);
				actual.IsReadOnly.Should().BeFalse();
			}
		);

		[Property]
		public Property AsSet() => FCU.ForAll(
			Arbs.Int().ListOf(),
			ls => {
				var actual = ls.AsSet();

				actual.CollectionShould().NonUniquelyContainExactly(ls);
				actual.IsReadOnly.Should().BeTrue();
			}
		);

		[Property]
		public Property AsMutableSet() => FCU.ForAll(
			Arbs.Int().ListOf(),
			ls => {
				var actual = ls.AsMutableSet();

				actual.CollectionShould().NonUniquelyContainExactly(ls);
				actual.IsReadOnly.Should().BeFalse();
			}
		);

		#region test utils

		private static int GetTestExpected(IList<int> ls, Func<int, int, int> accumulator) {
			var n = 0;
			for (var i = 0; i < ls.Count; i++) {
				n += accumulator(ls[i], i);
			}
			return n;
		}

		private static Func<int, int, int> GetTestAccumulator(int a) => (x, i) => a * x;
		private static Func<int, int, int> GetTestAccumulator_Ix(int a, int b) => (x, i) => a * x + b * i;

		#endregion
	}
}
