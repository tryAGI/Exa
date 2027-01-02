#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DecisionQuestion : global::System.IEquatable<DecisionQuestion>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionQuestionDiscriminatorType? Type { get; }

        /// <summary>
        /// A yes/no question, written as a statement that is true or false. Answered with the probability that it is true.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionNoulQuestion? Noul { get; init; }
#else
        public global::Exa.DecisionNoulQuestion? Noul { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Noul))]
#endif
        public bool IsNoul => Noul != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNoul(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.DecisionNoulQuestion? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionNoulQuestion PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        /// A pick among named options. Answered with one option, a probability for each and a confidence.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionChoiceQuestion? Choice { get; init; }
#else
        public global::Exa.DecisionChoiceQuestion? Choice { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Choice))]
#endif
        public bool IsChoice => Choice != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChoice(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.DecisionChoiceQuestion? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionChoiceQuestion PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        /// A rating against ordered levels. Answered with the probability-weighted mean of the level indices, a probability for each level and a confidence.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionScoreQuestion? Score { get; init; }
#else
        public global::Exa.DecisionScoreQuestion? Score { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Score))]
#endif
        public bool IsScore => Score != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScore(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.DecisionScoreQuestion? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionScoreQuestion PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionQuestion(global::Exa.DecisionNoulQuestion value) => new DecisionQuestion((global::Exa.DecisionNoulQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionNoulQuestion?(DecisionQuestion @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public DecisionQuestion(global::Exa.DecisionNoulQuestion? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionQuestion FromNoul(global::Exa.DecisionNoulQuestion? value) => new DecisionQuestion(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionQuestion(global::Exa.DecisionChoiceQuestion value) => new DecisionQuestion((global::Exa.DecisionChoiceQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionChoiceQuestion?(DecisionQuestion @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public DecisionQuestion(global::Exa.DecisionChoiceQuestion? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionQuestion FromChoice(global::Exa.DecisionChoiceQuestion? value) => new DecisionQuestion(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionQuestion(global::Exa.DecisionScoreQuestion value) => new DecisionQuestion((global::Exa.DecisionScoreQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionScoreQuestion?(DecisionQuestion @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public DecisionQuestion(global::Exa.DecisionScoreQuestion? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionQuestion FromScore(global::Exa.DecisionScoreQuestion? value) => new DecisionQuestion(value);

        /// <summary>
        ///
        /// </summary>
        public DecisionQuestion(
            global::Exa.DecisionQuestionDiscriminatorType? type,
            global::Exa.DecisionNoulQuestion? noul,
            global::Exa.DecisionChoiceQuestion? choice,
            global::Exa.DecisionScoreQuestion? score
            )
        {
            Type = type;

            Noul = noul;
            Choice = choice;
            Score = score;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Score as object ??
            Choice as object ??
            Noul as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Noul?.ToString() ??
            Choice?.ToString() ??
            Score?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsChoice && !IsScore || !IsNoul && IsChoice && !IsScore || !IsNoul && !IsChoice && IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Exa.DecisionNoulQuestion, TResult>? noul = null,
            global::System.Func<global::Exa.DecisionChoiceQuestion, TResult>? choice = null,
            global::System.Func<global::Exa.DecisionScoreQuestion, TResult>? score = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0 && noul != null)
            {
                return noul(__value0);
            }
            else if (Choice is { } __value1 && choice != null)
            {
                return choice(__value1);
            }
            else if (Score is { } __value2 && score != null)
            {
                return score(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Exa.DecisionNoulQuestion>? noul = null,

            global::System.Action<global::Exa.DecisionChoiceQuestion>? choice = null,

            global::System.Action<global::Exa.DecisionScoreQuestion>? score = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0)
            {
                noul?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Exa.DecisionNoulQuestion>? noul = null,
            global::System.Action<global::Exa.DecisionChoiceQuestion>? choice = null,
            global::System.Action<global::Exa.DecisionScoreQuestion>? score = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0)
            {
                noul?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Noul,
                typeof(global::Exa.DecisionNoulQuestion),
                Choice,
                typeof(global::Exa.DecisionChoiceQuestion),
                Score,
                typeof(global::Exa.DecisionScoreQuestion),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(DecisionQuestion other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionNoulQuestion?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionChoiceQuestion?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionScoreQuestion?>.Default.Equals(Score, other.Score)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(DecisionQuestion obj1, DecisionQuestion obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<DecisionQuestion>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DecisionQuestion obj1, DecisionQuestion obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DecisionQuestion o && Equals(o);
        }
    }
}
