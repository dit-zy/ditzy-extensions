/*
 SPDX-License-Identifier: MIT

 Copyright 2025 ditzy

 Use of this source code is governed by an MIT-style
 license that can be found in the LICENSE file or at
 https://opensource.org/licenses/MIT.
 */

using System;
using System.IO;
using System.Numerics;
using FluentAssertions;
using FluentAssertions.Execution;
using FluentAssertions.Primitives;

namespace DitzyExtensions.Tests.TestUtils {
	public abstract class VectorAssertions<S, A> : ReferenceTypeAssertions<S, VectorAssertions<S, A>>
		where A : VectorAssertions<S, A> {
		private readonly AssertionChain _chain;

		public VectorAssertions(S instance, AssertionChain chain) : base(instance, chain) {
			_chain = chain;
		}

		protected virtual float X => throw new ArgumentException($"{typeof(S)} has no X component.");
		protected virtual float Y => throw new ArgumentException($"{typeof(S)} has no Y component.");
		protected virtual float Z => throw new ArgumentException($"{typeof(S)} has no Z component.");
		protected virtual float W => throw new ArgumentException($"{typeof(S)} has no W component.");

		protected bool IsFinite(float component) => !float.IsNaN(component) && !float.IsInfinity(component);
		protected virtual bool IsFinite(S vector) => throw new NotImplementedException();

		[CustomAssertion]
		public AndConstraint<VectorAssertions<S, A>> HaveX(
			float x,
			float toleranceFactor = 0,
			string because = "",
			params object[] becauseArgs
		) =>
			HaveComponent("X", X, x, toleranceFactor, because, becauseArgs);

		[CustomAssertion]
		public AndConstraint<VectorAssertions<S, A>> HaveY(
			float y,
			float toleranceFactor = 0,
			string because = "",
			params object[] becauseArgs
		) =>
			HaveComponent("Y", Y, y, toleranceFactor, because, becauseArgs);

		[CustomAssertion]
		public AndConstraint<VectorAssertions<S, A>> HaveZ(
			float z,
			float toleranceFactor = 0,
			string because = "",
			params object[] becauseArgs
		) =>
			HaveComponent("Z", Z, z, toleranceFactor, because, becauseArgs);

		[CustomAssertion]
		public AndConstraint<VectorAssertions<S, A>> HaveW(
			float w,
			float toleranceFactor = 0,
			string because = "",
			params object[] becauseArgs
		) =>
			HaveComponent("W", W, w, toleranceFactor, because, becauseArgs);

		protected AndConstraint<VectorAssertions<S, A>> HaveComponent(
			string componentName,
			float componentValue,
			float expectedValue,
			float toleranceFactor,
			string because,
			object[] becauseArgs
		) {
			_chain
				.BecauseOf(because, becauseArgs)
				.ForCondition(CompareComponent(componentValue, expectedValue, toleranceFactor))
				.WithDefaultIdentifier(Identifier)
				.FailWith(
					"Expected {context} to have an {2} component of {0}{reason}, but found {1}.",
					expectedValue,
					componentValue,
					componentName
				);

			return new AndConstraint<VectorAssertions<S, A>>(this);
		}

		[CustomAssertion]
		public AndConstraint<VectorAssertions<S, A>> Be(
			S expected,
			float toleranceFactor = 0,
			string because = "",
			params object[] becauseArgs
		) {
			_chain
				.BecauseOf(because, becauseArgs)
				.ForCondition(CompareVectors(Subject, expected, toleranceFactor))
				.WithDefaultIdentifier(Identifier)
				.FailWith("Expected {context} to equal {0}{reason}, but found {1}.", expected, Subject);

			return new AndConstraint<VectorAssertions<S, A>>(this);
		}

		protected bool CompareVectors(S a, S b, float toleranceFactor) {
			if (a != null && a.Equals(b)) return true;
			if (!IsFinite(a) || !IsFinite(b)) return false;
			if (toleranceFactor <= 0f) return false;
			return CompareComponents(a, b, toleranceFactor);
		}

		protected bool CompareComponent(float a, float b, float toleranceFactor) {
			float scale = Math.Max(Math.Abs(a), Math.Abs(b));
			return Math.Abs((a / scale) - (b / scale)) <= toleranceFactor;
		}

		protected virtual bool CompareComponents(S a, S b, float toleranceFactor) => throw new NotImplementedException();
	}

	public class Vector2Assertions : VectorAssertions<Vector2, Vector2Assertions> {
		public Vector2Assertions(Vector2 instance, AssertionChain chain) : base(instance, chain) { }
		protected override string Identifier => "vector2";
		protected override float X => Subject.X;
		protected override float Y => Subject.Y;

		protected override bool IsFinite(Vector2 vector) =>
			IsFinite(vector.X) && IsFinite(vector.Y);

		protected override bool CompareComponents(Vector2 a, Vector2 b, float toleranceFactor) =>
			CompareComponent(a.X, b.X, toleranceFactor) && CompareComponent(a.Y, b.Y, toleranceFactor);
	}

	public class Vector3Assertions : VectorAssertions<Vector3, Vector3Assertions> {
		public Vector3Assertions(Vector3 instance, AssertionChain chain) : base(instance, chain) { }
		protected override string Identifier => "vector3";
		protected override float X => Subject.X;
		protected override float Y => Subject.Y;
		protected override float Z => Subject.Z;

		protected override bool IsFinite(Vector3 vector) =>
			IsFinite(vector.X) && IsFinite(vector.Y) && IsFinite(vector.Z);

		protected override bool CompareComponents(Vector3 a, Vector3 b, float toleranceFactor) =>
			CompareComponent(a.X, b.X, toleranceFactor)
			&& CompareComponent(a.Y, b.Y, toleranceFactor)
			&& CompareComponent(a.Z, b.Z, toleranceFactor);
	}

	public class Vector4Assertions : VectorAssertions<Vector4, Vector4Assertions> {
		public Vector4Assertions(Vector4 instance, AssertionChain chain) : base(instance, chain) { }
		protected override string Identifier => "vector4";
		protected override float X => Subject.X;
		protected override float Y => Subject.Y;
		protected override float Z => Subject.Z;
		protected override float W => Subject.W;

		protected override bool IsFinite(Vector4 vector) =>
			IsFinite(vector.X) && IsFinite(vector.Y) && IsFinite(vector.Z) && IsFinite(vector.W);

		protected override bool CompareComponents(Vector4 a, Vector4 b, float toleranceFactor) =>
			CompareComponent(a.X, b.X, toleranceFactor)
			&& CompareComponent(a.Y, b.Y, toleranceFactor)
			&& CompareComponent(a.Z, b.Z, toleranceFactor)
			&& CompareComponent(a.W, b.W, toleranceFactor);
	}
}
