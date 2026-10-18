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
		public static async Task<U> Then<T, U>(this Task<T> task, Func<T, U> onSuccess) =>
			onSuccess(await task);

		public static async Task<U> Then<T, U>(this Task<T> task, Func<T, Task<U>> onSuccess) =>
			await onSuccess(await task);

		public static async Task<Result<U, E>> Then<T, U, E>(
			this Task<T> task,
			Func<T, U> onSuccess,
			Func<Exception, E> onFailure
		) {
			try {
				return Result.Success<U, E>(onSuccess(await task));
			} catch (Exception e) {
				return Result.Failure<U, E>(onFailure(e));
			}
		}

		public static Task<Result<U, E>> Then<T, U, E>(
			this Task<T> task,
			Func<T, Task<U>> onSuccess,
			Func<Exception, E> onFailure
		) =>
			task.Then(
				onSuccess,
				e => Task.Run(() => onFailure(e))
			);

		public static Task<Result<U, E>> Then<T, U, E>(
			this Task<T> task,
			Func<T, U> onSuccess,
			Func<Exception, Task<E>> onFailure
		) =>
			task.Then(
				value => Task.Run(() => onSuccess(value)),
				onFailure
			);

		public static Task<Result<U, E>> Then<T, U, E>(
			this Task<T> task,
			Func<T, Task<U>> onSuccess,
			Func<Exception, Task<E>> onFailure
		) {
			return Convert().Unwrap();

			async Task<Task<Result<U, E>>> Convert() {
				try {
					return onSuccess(await task).Then(Result.Success<U, E>);
				} catch (Exception e) {
					return onFailure(e).Then(Result.Failure<U, E>);
				}
			}
		}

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
			task.Then<T, T, E>(value => value, _ => onFailure());

		public static Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<Exception, E> onFailure) =>
			task.Then<T, T, E>(value => value, onFailure);

		public static Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<Task<E>> onFailure) =>
			task.Then<T, T, E>(value => value, _ => onFailure());

		public static Task<Result<T, E>> Else<T, E>(this Task<T> task, Func<Exception, Task<E>> onFailure) =>
			task.Then<T, T, E>(value => value, onFailure);

		public static async Task<IEnumerable<U>> Select<T, U>(this Task<IEnumerable<T>> task, Func<T, U> transform) =>
			(await task).Select(transform);

		public static async Task<IEnumerable<T>> ForEach<T>(this Task<IEnumerable<T>> task, Action<T> action) =>
			(await task).Select(value => {
					action(value);
					return value;
				}
			);
	}
}
