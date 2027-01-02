
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionAnswerOutputDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Choice,
        /// <summary>
        ///
        /// </summary>
        Noul,
        /// <summary>
        ///
        /// </summary>
        Refusal,
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionAnswerOutputDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionAnswerOutputDiscriminatorType value)
        {
            return value switch
            {
                DecisionAnswerOutputDiscriminatorType.Choice => "choice",
                DecisionAnswerOutputDiscriminatorType.Noul => "noul",
                DecisionAnswerOutputDiscriminatorType.Refusal => "refusal",
                DecisionAnswerOutputDiscriminatorType.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionAnswerOutputDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionAnswerOutputDiscriminatorType.Choice,
                "noul" => DecisionAnswerOutputDiscriminatorType.Noul,
                "refusal" => DecisionAnswerOutputDiscriminatorType.Refusal,
                "score" => DecisionAnswerOutputDiscriminatorType.Score,
                _ => null,
            };
        }
    }
}