
#nullable enable

namespace Exa
{
    /// <summary>
    /// A product. This is a CLOSED enum: the listed values are exhaustive.
    /// </summary>
    public enum GetCostsProduct
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Answer,
        /// <summary>
        ///
        /// </summary>
        Contents,
        /// <summary>
        ///
        /// </summary>
        Context,
        /// <summary>
        ///
        /// </summary>
        DeepSearch,
        /// <summary>
        ///
        /// </summary>
        FixedFees,
        /// <summary>
        ///
        /// </summary>
        Research,
        /// <summary>
        ///
        /// </summary>
        Search,
        /// <summary>
        ///
        /// </summary>
        Websets,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetCostsProductExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCostsProduct value)
        {
            return value switch
            {
                GetCostsProduct.Agent => "agent",
                GetCostsProduct.Answer => "answer",
                GetCostsProduct.Contents => "contents",
                GetCostsProduct.Context => "context",
                GetCostsProduct.DeepSearch => "deepSearch",
                GetCostsProduct.FixedFees => "fixedFees",
                GetCostsProduct.Research => "research",
                GetCostsProduct.Search => "search",
                GetCostsProduct.Websets => "websets",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCostsProduct? ToEnum(string value)
        {
            return value switch
            {
                "agent" => GetCostsProduct.Agent,
                "answer" => GetCostsProduct.Answer,
                "contents" => GetCostsProduct.Contents,
                "context" => GetCostsProduct.Context,
                "deepSearch" => GetCostsProduct.DeepSearch,
                "fixedFees" => GetCostsProduct.FixedFees,
                "research" => GetCostsProduct.Research,
                "search" => GetCostsProduct.Search,
                "websets" => GetCostsProduct.Websets,
                _ => null,
            };
        }
    }
}