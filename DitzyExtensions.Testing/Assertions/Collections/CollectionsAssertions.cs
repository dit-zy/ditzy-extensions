/*
 SPDX-License-Identifier: MIT

 Copyright 2025 ditzy

 Use of this source code is governed by an MIT-style
 license that can be found in the LICENSE file or at
 https://opensource.org/licenses/MIT.
 */

using System.Collections.Generic;
using System.Linq;
using DitzyExtensions.Collection;
using FluentAssertions;
using FluentAssertions.Collections;
using FluentAssertions.Execution;

namespace DitzyExtensions.Testing.Assertions.Collections {
	public class CollectionsAssertions<T>
		: CollectionsAssertions<IEnumerable<T>, T> {
		public CollectionsAssertions(IEnumerable<T> actualValue, AssertionChain assertionChain)
			: base(actualValue, assertionChain) { }
	}

	public class CollectionsAssertions<TCollection, T>
		: CollectionsAssertions<TCollection, T, CollectionsAssertions<TCollection, T>>
		where TCollection : IEnumerable<T> {
		public CollectionsAssertions(TCollection actualValue, AssertionChain assertionChain)
			: base(actualValue, assertionChain) { }
	}

	public class CollectionsAssertions<TCollection, T, TAssertions>
		: GenericCollectionAssertions<TCollection, T, TAssertions>
		where TCollection : IEnumerable<T>
		where TAssertions : GenericCollectionAssertions<TCollection, T, TAssertions> {
		protected override string Identifier => "collection";

		public CollectionsAssertions(TCollection actualValue, AssertionChain assertionChain)
			: base(actualValue, assertionChain) { }

		[CustomAssertion]
		public AndConstraint<CollectionsAssertions<TCollection, T, TAssertions>>
			ContainExactlyInAnyOrder(IEnumerable<T> expected, string because = "", params object[] becauseArgs) {
			var actual = Subject.AsMutableList();
			var expectedList = expected.AsList();

			var chain = CurrentAssertionChain;

			chain = chain.BecauseOf(because, becauseArgs);

			var missing = new List<T>();
			expectedList.ForEach(x => {
					if (actual.Remove(x)) return;
					missing.Add(x);
				}
			);

			var extra = actual.AsList();

			chain = chain.ForCondition(missing.IsEmpty() && extra.IsEmpty());

			if (missing.IsNotEmpty() && extra.IsNotEmpty()) {
				chain.FailWith(
					"Expected {context:collection} {0} to contain exactly the values {1}{reason}.\n\nmissing: {2}\n\nextra: {3}",
					Subject,
					expectedList,
					missing,
					extra
				);
			} else if (missing.IsNotEmpty()) {
				chain.FailWith(
					"Expected {context:collection} {0} to contain exactly the values {1}{reason}.\n\nmissing: {2}",
					Subject,
					expectedList,
					missing
				);
			} else if (extra.IsNotEmpty()) {
				chain.FailWith(
					"Expected {context:collection} {0} to contain exactly the values {1}{reason}.\n\nextra: {3}",
					Subject,
					expectedList,
					extra
				);
			}

			return new AndConstraint<CollectionsAssertions<TCollection, T, TAssertions>>(this);
		}

		[CustomAssertion]
		public AndConstraint<CollectionsAssertions<TCollection, T, TAssertions>>
			NonUniquelyContainExactly(IEnumerable<T> expected, string because = "", params object[] becauseArgs) {
			var actual = Subject.AsList();
			var expectedList = expected.AsList();

			var chain = CurrentAssertionChain;

			chain = chain.BecauseOf(because, becauseArgs);

			var missing = expectedList
				.Where(x => !actual.Contains(x))
				.AsList();

			var extra = actual
				.Where(x => !expectedList.Contains(x))
				.AsList();

			chain = chain.ForCondition(missing.IsEmpty() && extra.IsEmpty());
			
			if (missing.IsNotEmpty() && extra.IsNotEmpty()) {
				chain.FailWith(
					"Expected {context:collection} {0} to non-uniquely contain exactly the values {1}{reason}.\n\nmissing: {2}\n\nextra: {3}",
					Subject,
					expectedList,
					missing,
					extra
				);
			} else if (missing.IsNotEmpty()) {
				chain.FailWith(
					"Expected {context:collection} {0} to non-uniquely contain exactly the values {1}{reason}.\n\nmissing: {2}",
					Subject,
					expectedList,
					missing
				);
			} else if (extra.IsNotEmpty()) {
				chain.FailWith(
					"Expected {context:collection} {0} to non-uniquely contain exactly the values {1}{reason}.\n\nextra: {3}",
					Subject,
					expectedList,
					extra
				);
			}

			return new AndConstraint<CollectionsAssertions<TCollection, T, TAssertions>>(this);
		}
	}

	public static class CollectionsAssertionsExtensions {
		public static CollectionsAssertions<T> CollectionShould<T>(this IEnumerable<T> source) {
			var chain = AssertionChain.GetOrCreate();
			return new CollectionsAssertions<T>(source, chain);
		}
	}
}
