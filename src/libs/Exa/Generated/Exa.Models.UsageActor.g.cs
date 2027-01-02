#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Exa
{
    /// <summary>
    /// Who made the requests, by `type`.
    /// </summary>
    public readonly partial struct UsageActor : global::System.IEquatable<UsageActor>
    {
        /// <summary>
        /// A team member.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.UsageUserActor? User { get; init; }
#else
        public global::Exa.UsageUserActor? User { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(User))]
#endif
        public bool IsUser => User != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUser(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.UsageUserActor? value)
        {
            value = User;
            return IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageUserActor PickUser() => User is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'User' but the value was {ToString()}.");

        /// <summary>
        /// A team API key, including keys a member created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.UsageApiKeyActor? ApiKey { get; init; }
#else
        public global::Exa.UsageApiKeyActor? ApiKey { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiKey))]
#endif
        public bool IsApiKey => ApiKey != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiKey(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.UsageApiKeyActor? value)
        {
            value = ApiKey;
            return IsApiKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageApiKeyActor PickApiKey() => ApiKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKey' but the value was {ToString()}.");

        /// <summary>
        /// An actor of a type not listed here. Treat it as a generic actor.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.UsageOtherActor? Other { get; init; }
#else
        public global::Exa.UsageOtherActor? Other { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Other))]
#endif
        public bool IsOther => Other != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOther(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.UsageOtherActor? value)
        {
            value = Other;
            return IsOther;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageOtherActor PickOther() => Other is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Other' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UsageActor(global::Exa.UsageUserActor value) => new UsageActor((global::Exa.UsageUserActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.UsageUserActor?(UsageActor @this) => @this.User;

        /// <summary>
        ///
        /// </summary>
        public UsageActor(global::Exa.UsageUserActor? value)
        {
            User = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UsageActor FromUser(global::Exa.UsageUserActor? value) => new UsageActor(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UsageActor(global::Exa.UsageApiKeyActor value) => new UsageActor((global::Exa.UsageApiKeyActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.UsageApiKeyActor?(UsageActor @this) => @this.ApiKey;

        /// <summary>
        ///
        /// </summary>
        public UsageActor(global::Exa.UsageApiKeyActor? value)
        {
            ApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UsageActor FromApiKey(global::Exa.UsageApiKeyActor? value) => new UsageActor(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UsageActor(global::Exa.UsageOtherActor value) => new UsageActor((global::Exa.UsageOtherActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.UsageOtherActor?(UsageActor @this) => @this.Other;

        /// <summary>
        ///
        /// </summary>
        public UsageActor(global::Exa.UsageOtherActor? value)
        {
            Other = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UsageActor FromOther(global::Exa.UsageOtherActor? value) => new UsageActor(value);

        /// <summary>
        ///
        /// </summary>
        public UsageActor(
            global::Exa.UsageUserActor? user,
            global::Exa.UsageApiKeyActor? apiKey,
            global::Exa.UsageOtherActor? other
            )
        {
            User = user;
            ApiKey = apiKey;
            Other = other;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Other as object ??
            ApiKey as object ??
            User as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            User?.ToString() ??
            ApiKey?.ToString() ??
            Other?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUser && !IsApiKey && !IsOther || !IsUser && IsApiKey && !IsOther || !IsUser && !IsApiKey && IsOther;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Exa.UsageUserActor, TResult>? user = null,
            global::System.Func<global::Exa.UsageApiKeyActor, TResult>? apiKey = null,
            global::System.Func<global::Exa.UsageOtherActor, TResult>? other = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0 && user != null)
            {
                return user(__value0);
            }
            else if (ApiKey is { } __value1 && apiKey != null)
            {
                return apiKey(__value1);
            }
            else if (Other is { } __value2 && other != null)
            {
                return other(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Exa.UsageUserActor>? user = null,

            global::System.Action<global::Exa.UsageApiKeyActor>? apiKey = null,

            global::System.Action<global::Exa.UsageOtherActor>? other = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (ApiKey is { } __value1)
            {
                apiKey?.Invoke(__value1);
            }
            else if (Other is { } __value2)
            {
                other?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Exa.UsageUserActor>? user = null,
            global::System.Action<global::Exa.UsageApiKeyActor>? apiKey = null,
            global::System.Action<global::Exa.UsageOtherActor>? other = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (ApiKey is { } __value1)
            {
                apiKey?.Invoke(__value1);
            }
            else if (Other is { } __value2)
            {
                other?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                User,
                typeof(global::Exa.UsageUserActor),
                ApiKey,
                typeof(global::Exa.UsageApiKeyActor),
                Other,
                typeof(global::Exa.UsageOtherActor),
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
        public bool Equals(UsageActor other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Exa.UsageUserActor?>.Default.Equals(User, other.User) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.UsageApiKeyActor?>.Default.Equals(ApiKey, other.ApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.UsageOtherActor?>.Default.Equals(Other, other.Other)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UsageActor obj1, UsageActor obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UsageActor>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UsageActor obj1, UsageActor obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UsageActor o && Equals(o);
        }
    }
}
