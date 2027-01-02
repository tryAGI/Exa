
#nullable enable

namespace Exa
{
    /// <summary>
    /// A dimension to group by. This is a CLOSED enum: the listed values are exhaustive.
    /// </summary>
    public enum GetUsageGroupByItem
    {
        /// <summary>
        ///
        /// </summary>
        Actor,
        /// <summary>
        ///
        /// </summary>
        Product,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetUsageGroupByItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetUsageGroupByItem value)
        {
            return value switch
            {
                GetUsageGroupByItem.Actor => "actor",
                GetUsageGroupByItem.Product => "product",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetUsageGroupByItem? ToEnum(string value)
        {
            return value switch
            {
                "actor" => GetUsageGroupByItem.Actor,
                "product" => GetUsageGroupByItem.Product,
                _ => null,
            };
        }
    }
}