
#nullable enable

namespace Exa
{
    /// <summary>
    /// A dimension to group by. This is a CLOSED enum: the listed values are exhaustive.
    /// </summary>
    public enum GetCostsGroupByItem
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
    public static class GetCostsGroupByItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCostsGroupByItem value)
        {
            return value switch
            {
                GetCostsGroupByItem.Actor => "actor",
                GetCostsGroupByItem.Product => "product",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCostsGroupByItem? ToEnum(string value)
        {
            return value switch
            {
                "actor" => GetCostsGroupByItem.Actor,
                "product" => GetCostsGroupByItem.Product,
                _ => null,
            };
        }
    }
}