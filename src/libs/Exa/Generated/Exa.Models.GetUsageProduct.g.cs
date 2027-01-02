
#nullable enable

namespace Exa
{
    /// <summary>
    /// A product. This is a CLOSED enum: the listed values are exhaustive.
    /// </summary>
    public enum GetUsageProduct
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
        Research,
        /// <summary>
        ///
        /// </summary>
        Search,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetUsageProductExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetUsageProduct value)
        {
            return value switch
            {
                GetUsageProduct.Agent => "agent",
                GetUsageProduct.Answer => "answer",
                GetUsageProduct.Contents => "contents",
                GetUsageProduct.Context => "context",
                GetUsageProduct.DeepSearch => "deepSearch",
                GetUsageProduct.Research => "research",
                GetUsageProduct.Search => "search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetUsageProduct? ToEnum(string value)
        {
            return value switch
            {
                "agent" => GetUsageProduct.Agent,
                "answer" => GetUsageProduct.Answer,
                "contents" => GetUsageProduct.Contents,
                "context" => GetUsageProduct.Context,
                "deepSearch" => GetUsageProduct.DeepSearch,
                "research" => GetUsageProduct.Research,
                "search" => GetUsageProduct.Search,
                _ => null,
            };
        }
    }
}