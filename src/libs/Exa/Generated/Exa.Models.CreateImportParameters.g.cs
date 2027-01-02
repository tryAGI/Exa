#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateImportParameters : global::System.IEquatable<CreateImportParameters>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.CreateImportParametersVariant1? CreateImportParametersVariant1 { get; init; }
#else
        public global::Exa.CreateImportParametersVariant1? CreateImportParametersVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateImportParametersVariant1))]
#endif
        public bool IsCreateImportParametersVariant1 => CreateImportParametersVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateImportParametersVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.CreateImportParametersVariant1? value)
        {
            value = CreateImportParametersVariant1;
            return IsCreateImportParametersVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1 PickCreateImportParametersVariant1() => CreateImportParametersVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateImportParametersVariant1' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateImportParameters(global::Exa.CreateImportParametersVariant1 value) => new CreateImportParameters((global::Exa.CreateImportParametersVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.CreateImportParametersVariant1?(CreateImportParameters @this) => @this.CreateImportParametersVariant1;

        /// <summary>
        ///
        /// </summary>
        public CreateImportParameters(global::Exa.CreateImportParametersVariant1? value)
        {
            CreateImportParametersVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateImportParameters FromCreateImportParametersVariant1(global::Exa.CreateImportParametersVariant1? value) => new CreateImportParameters(value);

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CreateImportParametersVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CreateImportParametersVariant1?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCreateImportParametersVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Exa.CreateImportParametersVariant1, TResult>? createImportParametersVariant1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CreateImportParametersVariant1 is { } __value0 && createImportParametersVariant1 != null)
            {
                return createImportParametersVariant1(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Exa.CreateImportParametersVariant1>? createImportParametersVariant1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CreateImportParametersVariant1 is { } __value0)
            {
                createImportParametersVariant1?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Exa.CreateImportParametersVariant1>? createImportParametersVariant1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CreateImportParametersVariant1 is { } __value0)
            {
                createImportParametersVariant1?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CreateImportParametersVariant1,
                typeof(global::Exa.CreateImportParametersVariant1),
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
        public bool Equals(CreateImportParameters other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Exa.CreateImportParametersVariant1?>.Default.Equals(CreateImportParametersVariant1, other.CreateImportParametersVariant1)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateImportParameters obj1, CreateImportParameters obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateImportParameters>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateImportParameters obj1, CreateImportParameters obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateImportParameters o && Equals(o);
        }
    }
}
