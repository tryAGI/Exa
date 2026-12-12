#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct MonitorWebhookEvent : global::System.IEquatable<MonitorWebhookEvent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? MonitorCreated { get; init; }
#else
        public global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? MonitorCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MonitorCreated))]
#endif
        public bool IsMonitorCreated => MonitorCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMonitorCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? value)
        {
            value = MonitorCreated;
            return IsMonitorCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent PickMonitorCreated() => MonitorCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? MonitorUpdated { get; init; }
#else
        public global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? MonitorUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MonitorUpdated))]
#endif
        public bool IsMonitorUpdated => MonitorUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMonitorUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? value)
        {
            value = MonitorUpdated;
            return IsMonitorUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent PickMonitorUpdated() => MonitorUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorUpdated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? MonitorDeleted { get; init; }
#else
        public global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? MonitorDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MonitorDeleted))]
#endif
        public bool IsMonitorDeleted => MonitorDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMonitorDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? value)
        {
            value = MonitorDeleted;
            return IsMonitorDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent PickMonitorDeleted() => MonitorDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorDeleted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? MonitorRunCreated { get; init; }
#else
        public global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? MonitorRunCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MonitorRunCreated))]
#endif
        public bool IsMonitorRunCreated => MonitorRunCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMonitorRunCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? value)
        {
            value = MonitorRunCreated;
            return IsMonitorRunCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent PickMonitorRunCreated() => MonitorRunCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorRunCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? MonitorRunCompleted { get; init; }
#else
        public global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? MonitorRunCompleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MonitorRunCompleted))]
#endif
        public bool IsMonitorRunCompleted => MonitorRunCompleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMonitorRunCompleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? value)
        {
            value = MonitorRunCompleted;
            return IsMonitorRunCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent PickMonitorRunCompleted() => MonitorRunCompleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorRunCompleted' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent value) => new MonitorWebhookEvent((global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent?(MonitorWebhookEvent @this) => @this.MonitorCreated;

        /// <summary>
        ///
        /// </summary>
        public MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? value)
        {
            MonitorCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MonitorWebhookEvent FromMonitorCreated(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? value) => new MonitorWebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent value) => new MonitorWebhookEvent((global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent?(MonitorWebhookEvent @this) => @this.MonitorUpdated;

        /// <summary>
        ///
        /// </summary>
        public MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? value)
        {
            MonitorUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MonitorWebhookEvent FromMonitorUpdated(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? value) => new MonitorWebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent value) => new MonitorWebhookEvent((global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent?(MonitorWebhookEvent @this) => @this.MonitorDeleted;

        /// <summary>
        ///
        /// </summary>
        public MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? value)
        {
            MonitorDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MonitorWebhookEvent FromMonitorDeleted(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? value) => new MonitorWebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent value) => new MonitorWebhookEvent((global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent?(MonitorWebhookEvent @this) => @this.MonitorRunCreated;

        /// <summary>
        ///
        /// </summary>
        public MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? value)
        {
            MonitorRunCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MonitorWebhookEvent FromMonitorRunCreated(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? value) => new MonitorWebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent value) => new MonitorWebhookEvent((global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent?(MonitorWebhookEvent @this) => @this.MonitorRunCompleted;

        /// <summary>
        ///
        /// </summary>
        public MonitorWebhookEvent(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? value)
        {
            MonitorRunCompleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MonitorWebhookEvent FromMonitorRunCompleted(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? value) => new MonitorWebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public MonitorWebhookEvent(
            global::Exa.MonitorWebhookEventDiscriminatorType? type,
            global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? monitorCreated,
            global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? monitorUpdated,
            global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? monitorDeleted,
            global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? monitorRunCreated,
            global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? monitorRunCompleted
            )
        {
            Type = type;

            MonitorCreated = monitorCreated;
            MonitorUpdated = monitorUpdated;
            MonitorDeleted = monitorDeleted;
            MonitorRunCreated = monitorRunCreated;
            MonitorRunCompleted = monitorRunCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MonitorRunCompleted as object ??
            MonitorRunCreated as object ??
            MonitorDeleted as object ??
            MonitorUpdated as object ??
            MonitorCreated as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            MonitorCreated?.ToString() ??
            MonitorUpdated?.ToString() ??
            MonitorDeleted?.ToString() ??
            MonitorRunCreated?.ToString() ??
            MonitorRunCompleted?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsMonitorCreated && IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsMonitorCreated && !IsMonitorUpdated && IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && IsMonitorRunCreated && !IsMonitorRunCompleted || !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && IsMonitorRunCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent, TResult>? monitorCreated = null,
            global::System.Func<global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent, TResult>? monitorUpdated = null,
            global::System.Func<global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent, TResult>? monitorDeleted = null,
            global::System.Func<global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent, TResult>? monitorRunCreated = null,
            global::System.Func<global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent, TResult>? monitorRunCompleted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (MonitorCreated is { } __value0 && monitorCreated != null)
            {
                return monitorCreated(__value0);
            }
            else if (MonitorUpdated is { } __value1 && monitorUpdated != null)
            {
                return monitorUpdated(__value1);
            }
            else if (MonitorDeleted is { } __value2 && monitorDeleted != null)
            {
                return monitorDeleted(__value2);
            }
            else if (MonitorRunCreated is { } __value3 && monitorRunCreated != null)
            {
                return monitorRunCreated(__value3);
            }
            else if (MonitorRunCompleted is { } __value4 && monitorRunCompleted != null)
            {
                return monitorRunCompleted(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent>? monitorCreated = null,

            global::System.Action<global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent>? monitorUpdated = null,

            global::System.Action<global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent>? monitorDeleted = null,

            global::System.Action<global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent>? monitorRunCreated = null,

            global::System.Action<global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent>? monitorRunCompleted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (MonitorCreated is { } __value0)
            {
                monitorCreated?.Invoke(__value0);
            }
            else if (MonitorUpdated is { } __value1)
            {
                monitorUpdated?.Invoke(__value1);
            }
            else if (MonitorDeleted is { } __value2)
            {
                monitorDeleted?.Invoke(__value2);
            }
            else if (MonitorRunCreated is { } __value3)
            {
                monitorRunCreated?.Invoke(__value3);
            }
            else if (MonitorRunCompleted is { } __value4)
            {
                monitorRunCompleted?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent>? monitorCreated = null,
            global::System.Action<global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent>? monitorUpdated = null,
            global::System.Action<global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent>? monitorDeleted = null,
            global::System.Action<global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent>? monitorRunCreated = null,
            global::System.Action<global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent>? monitorRunCompleted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (MonitorCreated is { } __value0)
            {
                monitorCreated?.Invoke(__value0);
            }
            else if (MonitorUpdated is { } __value1)
            {
                monitorUpdated?.Invoke(__value1);
            }
            else if (MonitorDeleted is { } __value2)
            {
                monitorDeleted?.Invoke(__value2);
            }
            else if (MonitorRunCreated is { } __value3)
            {
                monitorRunCreated?.Invoke(__value3);
            }
            else if (MonitorRunCompleted is { } __value4)
            {
                monitorRunCompleted?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                MonitorCreated,
                typeof(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent),
                MonitorUpdated,
                typeof(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent),
                MonitorDeleted,
                typeof(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent),
                MonitorRunCreated,
                typeof(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent),
                MonitorRunCompleted,
                typeof(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent),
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
        public bool Equals(MonitorWebhookEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent?>.Default.Equals(MonitorCreated, other.MonitorCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent?>.Default.Equals(MonitorUpdated, other.MonitorUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent?>.Default.Equals(MonitorDeleted, other.MonitorDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent?>.Default.Equals(MonitorRunCreated, other.MonitorRunCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent?>.Default.Equals(MonitorRunCompleted, other.MonitorRunCompleted)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(MonitorWebhookEvent obj1, MonitorWebhookEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<MonitorWebhookEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(MonitorWebhookEvent obj1, MonitorWebhookEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is MonitorWebhookEvent o && Equals(o);
        }
    }
}
