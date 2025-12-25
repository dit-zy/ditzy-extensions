/*
 SPDX-License-Identifier: MIT

 Copyright 2025 ditzy

 Use of this source code is governed by an MIT-style
 license that can be found in the LICENSE file or at
 https://opensource.org/licenses/MIT.
 */

using System.Collections.Generic;

namespace DitzyExtensions.Collection {
#if NET6_0_OR_GREATER
	public interface IMultiDict<K, V> : IEnumerable<(K Key, V Value)> where K : notnull {
#else
	public interface IMultiDict<K, V> : IEnumerable<(K Key, V Value)> {
#endif

		int Count { get; }

		int CountKeys { get; }

		IList<K> Keys { get; }

		IList<V> Values { get; }

		IList<V> this[K key] { get; set; }

		IDictionary<K, IList<V>> Unwrap();

		IEnumerable<(K key, IList<V> value)> UnwrapEnumerable();

#if NET6_0_OR_GREATER
		bool TryGetValues(K key, out IList<V>? values);
#else
		bool TryGetValues(K key, out IList<V> values);
#endif

		void Clear();

		bool ContainsKey(K key);

		void Add(K key, V value);

		void AddRange(K key, IEnumerable<V> values);

		bool Remove(K key);

		bool Remove(K key, V value);
	}
}
