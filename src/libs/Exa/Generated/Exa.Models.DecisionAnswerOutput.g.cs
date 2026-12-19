#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DecisionAnswerOutput : global::System.IEquatable<DecisionAnswerOutput>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutputDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionNoulAnswerOutput? Noul { get; init; }
#else
        public global::Exa.DecisionNoulAnswerOutput? Noul { get; }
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
            out global::Exa.DecisionNoulAnswerOutput? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionNoulAnswerOutput PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionChoiceAnswerOutput? Choice { get; init; }
#else
        public global::Exa.DecisionChoiceAnswerOutput? Choice { get; }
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
            out global::Exa.DecisionChoiceAnswerOutput? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionChoiceAnswerOutput PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionScoreAnswerOutput? Score { get; init; }
#else
        public global::Exa.DecisionScoreAnswerOutput? Score { get; }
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
            out global::Exa.DecisionScoreAnswerOutput? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionScoreAnswerOutput PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");

        /// <summary>
        /// No answer for this question. Handle it as its own outcome, not as false, the first option or a zero score.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.DecisionRefusalOutput? Refusal { get; init; }
#else
        public global::Exa.DecisionRefusalOutput? Refusal { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Refusal))]
#endif
        public bool IsRefusal => Refusal != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRefusal(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.DecisionRefusalOutput? value)
        {
            value = Refusal;
            return IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionRefusalOutput PickRefusal() => Refusal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Refusal' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionAnswerOutput(global::Exa.DecisionNoulAnswerOutput value) => new DecisionAnswerOutput((global::Exa.DecisionNoulAnswerOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionNoulAnswerOutput?(DecisionAnswerOutput @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public DecisionAnswerOutput(global::Exa.DecisionNoulAnswerOutput? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionAnswerOutput FromNoul(global::Exa.DecisionNoulAnswerOutput? value) => new DecisionAnswerOutput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionAnswerOutput(global::Exa.DecisionChoiceAnswerOutput value) => new DecisionAnswerOutput((global::Exa.DecisionChoiceAnswerOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionChoiceAnswerOutput?(DecisionAnswerOutput @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public DecisionAnswerOutput(global::Exa.DecisionChoiceAnswerOutput? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionAnswerOutput FromChoice(global::Exa.DecisionChoiceAnswerOutput? value) => new DecisionAnswerOutput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionAnswerOutput(global::Exa.DecisionScoreAnswerOutput value) => new DecisionAnswerOutput((global::Exa.DecisionScoreAnswerOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionScoreAnswerOutput?(DecisionAnswerOutput @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public DecisionAnswerOutput(global::Exa.DecisionScoreAnswerOutput? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionAnswerOutput FromScore(global::Exa.DecisionScoreAnswerOutput? value) => new DecisionAnswerOutput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionAnswerOutput(global::Exa.DecisionRefusalOutput value) => new DecisionAnswerOutput((global::Exa.DecisionRefusalOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.DecisionRefusalOutput?(DecisionAnswerOutput @this) => @this.Refusal;

        /// <summary>
        ///
        /// </summary>
        public DecisionAnswerOutput(global::Exa.DecisionRefusalOutput? value)
        {
            Refusal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionAnswerOutput FromRefusal(global::Exa.DecisionRefusalOutput? value) => new DecisionAnswerOutput(value);

        /// <summary>
        ///
        /// </summary>
        public DecisionAnswerOutput(
            global::Exa.DecisionAnswerOutputDiscriminatorType? type,
            global::Exa.DecisionNoulAnswerOutput? noul,
            global::Exa.DecisionChoiceAnswerOutput? choice,
            global::Exa.DecisionScoreAnswerOutput? score,
            global::Exa.DecisionRefusalOutput? refusal
            )
        {
            Type = type;

            Noul = noul;
            Choice = choice;
            Score = score;
            Refusal = refusal;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Refusal as object ??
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
            Score?.ToString() ??
            Refusal?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsChoice && !IsScore && !IsRefusal || !IsNoul && IsChoice && !IsScore && !IsRefusal || !IsNoul && !IsChoice && IsScore && !IsRefusal || !IsNoul && !IsChoice && !IsScore && IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Exa.DecisionNoulAnswerOutput, TResult>? noul = null,
            global::System.Func<global::Exa.DecisionChoiceAnswerOutput, TResult>? choice = null,
            global::System.Func<global::Exa.DecisionScoreAnswerOutput, TResult>? score = null,
            global::System.Func<global::Exa.DecisionRefusalOutput, TResult>? refusal = null,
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
            else if (Refusal is { } __value3 && refusal != null)
            {
                return refusal(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Exa.DecisionNoulAnswerOutput>? noul = null,

            global::System.Action<global::Exa.DecisionChoiceAnswerOutput>? choice = null,

            global::System.Action<global::Exa.DecisionScoreAnswerOutput>? score = null,

            global::System.Action<global::Exa.DecisionRefusalOutput>? refusal = null,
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
            else if (Refusal is { } __value3)
            {
                refusal?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Exa.DecisionNoulAnswerOutput>? noul = null,
            global::System.Action<global::Exa.DecisionChoiceAnswerOutput>? choice = null,
            global::System.Action<global::Exa.DecisionScoreAnswerOutput>? score = null,
            global::System.Action<global::Exa.DecisionRefusalOutput>? refusal = null,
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
            else if (Refusal is { } __value3)
            {
                refusal?.Invoke(__value3);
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
                typeof(global::Exa.DecisionNoulAnswerOutput),
                Choice,
                typeof(global::Exa.DecisionChoiceAnswerOutput),
                Score,
                typeof(global::Exa.DecisionScoreAnswerOutput),
                Refusal,
                typeof(global::Exa.DecisionRefusalOutput),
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
        public bool Equals(DecisionAnswerOutput other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionNoulAnswerOutput?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionChoiceAnswerOutput?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionScoreAnswerOutput?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.DecisionRefusalOutput?>.Default.Equals(Refusal, other.Refusal)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(DecisionAnswerOutput obj1, DecisionAnswerOutput obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<DecisionAnswerOutput>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DecisionAnswerOutput obj1, DecisionAnswerOutput obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DecisionAnswerOutput o && Equals(o);
        }
    }
}
