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
using System.Threading.Tasks;
using CSharpFunctionalExtensions;

namespace DitzyExtensions {
	public static class AsyncExtensions {
		#region then

		public static async Task Then(this Task task, Action onSuccess) {
			await task;
			onSuccess();
		}

		public static async Task<T> Then<T>(this Task task, Func<T> onSuccess) {
			await task;
			return onSuccess();
		}

		public static async Task<T> Then<T>(this Task task, Func<Task<T>> onSuccess) {
			await task;
			return await onSuccess();
		}

		public static async Task<T> Then<T>(this Task<T> task, Action onSuccess) {
			var value = await task;
			onSuccess();
			return value;
		}

		public static async Task<T> Then<T>(this Task<T> task, Action<T> onSuccess) {
			var value = await task;
			onSuccess(value);
			return value;
		}

		public static async Task<U> Then<T, U>(this Task<T> task, Func<T, U> onSuccess) =>
			onSuccess(await task);

		public static async Task<U> Then<T, U>(this Task<T> task, Func<T, Task<U>> onSuccess) =>
			await onSuccess(await task);

		#endregion

		#region else

		public static async Task<T> Else<T>(this Task<T> task, Action onFailure) {
			try {
				return await task;
			} catch (Exception) {
				onFailure();
				throw;
			}
		}

		public static async Task<T> Else<T>(this Task<T> task, Action<Exception> onFailure) {
			try {
				return await task;
			} catch (Exception e) {
				onFailure(e);
				throw;
			}
		}

		public static Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<E> onFailure) =>
			task.Else(_ => onFailure());

		public static async Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<Exception, E> onFailure) {
			try {
				return Result.Success<T, E>(await task);
			} catch (Exception e) {
				return Result.Failure<T, E>(onFailure(e));
			}
		}

		public static Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<Task<E>> onFailure) {
			return task.Else(_ => onFailure());
		}

		public static async Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<Exception, Task<E>> onFailure) {
			try {
				return Result.Success<T, E>(await task);
			} catch (Exception e) {
				return Result.Failure<T, E>(await onFailure(e));
			}
		}

		#endregion

		#region enumerables

		public static async Task<IEnumerable<U>> Select<T, U>(this Task<IEnumerable<T>> task, Func<T, U> transform) =>
			(await task).Select(transform);

		public static async Task<IEnumerable<T>> ForEach<T>(this Task<IEnumerable<T>> task, Action<T> action) =>
			(await task).Select(value => {
					action(value);
					return value;
				}
			);

		#endregion
	}
}
