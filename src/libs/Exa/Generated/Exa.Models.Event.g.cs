#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Event : global::System.IEquatable<Event>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetCreatedEvent? WebsetCreated { get; init; }
#else
        public global::Exa.WebsetCreatedEvent? WebsetCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetCreated))]
#endif
        public bool IsWebsetCreated => WebsetCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetCreatedEvent? value)
        {
            value = WebsetCreated;
            return IsWebsetCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetCreatedEvent PickWebsetCreated() => WebsetCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetDeletedEvent? WebsetDeleted { get; init; }
#else
        public global::Exa.WebsetDeletedEvent? WebsetDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetDeleted))]
#endif
        public bool IsWebsetDeleted => WebsetDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetDeletedEvent? value)
        {
            value = WebsetDeleted;
            return IsWebsetDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetDeletedEvent PickWebsetDeleted() => WebsetDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetDeleted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetIdleEvent? WebsetIdle { get; init; }
#else
        public global::Exa.WebsetIdleEvent? WebsetIdle { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetIdle))]
#endif
        public bool IsWebsetIdle => WebsetIdle != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetIdle(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetIdleEvent? value)
        {
            value = WebsetIdle;
            return IsWebsetIdle;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetIdleEvent PickWebsetIdle() => WebsetIdle is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetIdle' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetPausedEvent? WebsetPaused { get; init; }
#else
        public global::Exa.WebsetPausedEvent? WebsetPaused { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetPaused))]
#endif
        public bool IsWebsetPaused => WebsetPaused != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetPaused(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetPausedEvent? value)
        {
            value = WebsetPaused;
            return IsWebsetPaused;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetPausedEvent PickWebsetPaused() => WebsetPaused is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetPaused' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetItemCreatedEvent? WebsetItemCreated { get; init; }
#else
        public global::Exa.WebsetItemCreatedEvent? WebsetItemCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetItemCreated))]
#endif
        public bool IsWebsetItemCreated => WebsetItemCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetItemCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetItemCreatedEvent? value)
        {
            value = WebsetItemCreated;
            return IsWebsetItemCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCreatedEvent PickWebsetItemCreated() => WebsetItemCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetItemCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetItemEnrichedEvent? WebsetItemEnriched { get; init; }
#else
        public global::Exa.WebsetItemEnrichedEvent? WebsetItemEnriched { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetItemEnriched))]
#endif
        public bool IsWebsetItemEnriched => WebsetItemEnriched != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetItemEnriched(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetItemEnrichedEvent? value)
        {
            value = WebsetItemEnriched;
            return IsWebsetItemEnriched;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEnrichedEvent PickWebsetItemEnriched() => WebsetItemEnriched is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetItemEnriched' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetSearchCreatedEvent? WebsetSearchCreated { get; init; }
#else
        public global::Exa.WebsetSearchCreatedEvent? WebsetSearchCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetSearchCreated))]
#endif
        public bool IsWebsetSearchCreated => WebsetSearchCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetSearchCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetSearchCreatedEvent? value)
        {
            value = WebsetSearchCreated;
            return IsWebsetSearchCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCreatedEvent PickWebsetSearchCreated() => WebsetSearchCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetSearchCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetSearchUpdatedEvent? WebsetSearchUpdated { get; init; }
#else
        public global::Exa.WebsetSearchUpdatedEvent? WebsetSearchUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetSearchUpdated))]
#endif
        public bool IsWebsetSearchUpdated => WebsetSearchUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetSearchUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetSearchUpdatedEvent? value)
        {
            value = WebsetSearchUpdated;
            return IsWebsetSearchUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchUpdatedEvent PickWebsetSearchUpdated() => WebsetSearchUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetSearchUpdated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetSearchCanceledEvent? WebsetSearchCanceled { get; init; }
#else
        public global::Exa.WebsetSearchCanceledEvent? WebsetSearchCanceled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetSearchCanceled))]
#endif
        public bool IsWebsetSearchCanceled => WebsetSearchCanceled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetSearchCanceled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetSearchCanceledEvent? value)
        {
            value = WebsetSearchCanceled;
            return IsWebsetSearchCanceled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCanceledEvent PickWebsetSearchCanceled() => WebsetSearchCanceled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetSearchCanceled' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.WebsetSearchCompletedEvent? WebsetSearchCompleted { get; init; }
#else
        public global::Exa.WebsetSearchCompletedEvent? WebsetSearchCompleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebsetSearchCompleted))]
#endif
        public bool IsWebsetSearchCompleted => WebsetSearchCompleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebsetSearchCompleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.WebsetSearchCompletedEvent? value)
        {
            value = WebsetSearchCompleted;
            return IsWebsetSearchCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCompletedEvent PickWebsetSearchCompleted() => WebsetSearchCompleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebsetSearchCompleted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.ImportCreatedEvent? ImportCreated { get; init; }
#else
        public global::Exa.ImportCreatedEvent? ImportCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImportCreated))]
#endif
        public bool IsImportCreated => ImportCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImportCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.ImportCreatedEvent? value)
        {
            value = ImportCreated;
            return IsImportCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportCreatedEvent PickImportCreated() => ImportCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImportCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.ImportCompletedEvent? ImportCompleted { get; init; }
#else
        public global::Exa.ImportCompletedEvent? ImportCompleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImportCompleted))]
#endif
        public bool IsImportCompleted => ImportCompleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImportCompleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Exa.ImportCompletedEvent? value)
        {
            value = ImportCompleted;
            return IsImportCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportCompletedEvent PickImportCompleted() => ImportCompleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImportCompleted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorCreatedEvent? MonitorCreated { get; init; }
#else
        public global::Exa.MonitorCreatedEvent? MonitorCreated { get; }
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
            out global::Exa.MonitorCreatedEvent? value)
        {
            value = MonitorCreated;
            return IsMonitorCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorCreatedEvent PickMonitorCreated() => MonitorCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorUpdatedEvent? MonitorUpdated { get; init; }
#else
        public global::Exa.MonitorUpdatedEvent? MonitorUpdated { get; }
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
            out global::Exa.MonitorUpdatedEvent? value)
        {
            value = MonitorUpdated;
            return IsMonitorUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorUpdatedEvent PickMonitorUpdated() => MonitorUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorUpdated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorDeletedEvent? MonitorDeleted { get; init; }
#else
        public global::Exa.MonitorDeletedEvent? MonitorDeleted { get; }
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
            out global::Exa.MonitorDeletedEvent? value)
        {
            value = MonitorDeleted;
            return IsMonitorDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorDeletedEvent PickMonitorDeleted() => MonitorDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorDeleted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorRunCreatedEvent? MonitorRunCreated { get; init; }
#else
        public global::Exa.MonitorRunCreatedEvent? MonitorRunCreated { get; }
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
            out global::Exa.MonitorRunCreatedEvent? value)
        {
            value = MonitorRunCreated;
            return IsMonitorRunCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunCreatedEvent PickMonitorRunCreated() => MonitorRunCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorRunCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Exa.MonitorRunCompletedEvent? MonitorRunCompleted { get; init; }
#else
        public global::Exa.MonitorRunCompletedEvent? MonitorRunCompleted { get; }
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
            out global::Exa.MonitorRunCompletedEvent? value)
        {
            value = MonitorRunCompleted;
            return IsMonitorRunCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunCompletedEvent PickMonitorRunCompleted() => MonitorRunCompleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MonitorRunCompleted' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetCreatedEvent value) => new Event((global::Exa.WebsetCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetCreatedEvent?(Event @this) => @this.WebsetCreated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetCreatedEvent? value)
        {
            WebsetCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetCreated(global::Exa.WebsetCreatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetDeletedEvent value) => new Event((global::Exa.WebsetDeletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetDeletedEvent?(Event @this) => @this.WebsetDeleted;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetDeletedEvent? value)
        {
            WebsetDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetDeleted(global::Exa.WebsetDeletedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetIdleEvent value) => new Event((global::Exa.WebsetIdleEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetIdleEvent?(Event @this) => @this.WebsetIdle;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetIdleEvent? value)
        {
            WebsetIdle = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetIdle(global::Exa.WebsetIdleEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetPausedEvent value) => new Event((global::Exa.WebsetPausedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetPausedEvent?(Event @this) => @this.WebsetPaused;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetPausedEvent? value)
        {
            WebsetPaused = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetPaused(global::Exa.WebsetPausedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetItemCreatedEvent value) => new Event((global::Exa.WebsetItemCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetItemCreatedEvent?(Event @this) => @this.WebsetItemCreated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetItemCreatedEvent? value)
        {
            WebsetItemCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetItemCreated(global::Exa.WebsetItemCreatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetItemEnrichedEvent value) => new Event((global::Exa.WebsetItemEnrichedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetItemEnrichedEvent?(Event @this) => @this.WebsetItemEnriched;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetItemEnrichedEvent? value)
        {
            WebsetItemEnriched = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetItemEnriched(global::Exa.WebsetItemEnrichedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetSearchCreatedEvent value) => new Event((global::Exa.WebsetSearchCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetSearchCreatedEvent?(Event @this) => @this.WebsetSearchCreated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetSearchCreatedEvent? value)
        {
            WebsetSearchCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetSearchCreated(global::Exa.WebsetSearchCreatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetSearchUpdatedEvent value) => new Event((global::Exa.WebsetSearchUpdatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetSearchUpdatedEvent?(Event @this) => @this.WebsetSearchUpdated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetSearchUpdatedEvent? value)
        {
            WebsetSearchUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetSearchUpdated(global::Exa.WebsetSearchUpdatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetSearchCanceledEvent value) => new Event((global::Exa.WebsetSearchCanceledEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetSearchCanceledEvent?(Event @this) => @this.WebsetSearchCanceled;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetSearchCanceledEvent? value)
        {
            WebsetSearchCanceled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetSearchCanceled(global::Exa.WebsetSearchCanceledEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.WebsetSearchCompletedEvent value) => new Event((global::Exa.WebsetSearchCompletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.WebsetSearchCompletedEvent?(Event @this) => @this.WebsetSearchCompleted;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.WebsetSearchCompletedEvent? value)
        {
            WebsetSearchCompleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromWebsetSearchCompleted(global::Exa.WebsetSearchCompletedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.ImportCreatedEvent value) => new Event((global::Exa.ImportCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.ImportCreatedEvent?(Event @this) => @this.ImportCreated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.ImportCreatedEvent? value)
        {
            ImportCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromImportCreated(global::Exa.ImportCreatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.ImportCompletedEvent value) => new Event((global::Exa.ImportCompletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.ImportCompletedEvent?(Event @this) => @this.ImportCompleted;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.ImportCompletedEvent? value)
        {
            ImportCompleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromImportCompleted(global::Exa.ImportCompletedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.MonitorCreatedEvent value) => new Event((global::Exa.MonitorCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorCreatedEvent?(Event @this) => @this.MonitorCreated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.MonitorCreatedEvent? value)
        {
            MonitorCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromMonitorCreated(global::Exa.MonitorCreatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.MonitorUpdatedEvent value) => new Event((global::Exa.MonitorUpdatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorUpdatedEvent?(Event @this) => @this.MonitorUpdated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.MonitorUpdatedEvent? value)
        {
            MonitorUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromMonitorUpdated(global::Exa.MonitorUpdatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.MonitorDeletedEvent value) => new Event((global::Exa.MonitorDeletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorDeletedEvent?(Event @this) => @this.MonitorDeleted;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.MonitorDeletedEvent? value)
        {
            MonitorDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromMonitorDeleted(global::Exa.MonitorDeletedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.MonitorRunCreatedEvent value) => new Event((global::Exa.MonitorRunCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorRunCreatedEvent?(Event @this) => @this.MonitorRunCreated;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.MonitorRunCreatedEvent? value)
        {
            MonitorRunCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromMonitorRunCreated(global::Exa.MonitorRunCreatedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Event(global::Exa.MonitorRunCompletedEvent value) => new Event((global::Exa.MonitorRunCompletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Exa.MonitorRunCompletedEvent?(Event @this) => @this.MonitorRunCompleted;

        /// <summary>
        ///
        /// </summary>
        public Event(global::Exa.MonitorRunCompletedEvent? value)
        {
            MonitorRunCompleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Event FromMonitorRunCompleted(global::Exa.MonitorRunCompletedEvent? value) => new Event(value);

        /// <summary>
        ///
        /// </summary>
        public Event(
            global::Exa.EventDiscriminatorType? type,
            global::Exa.WebsetCreatedEvent? websetCreated,
            global::Exa.WebsetDeletedEvent? websetDeleted,
            global::Exa.WebsetIdleEvent? websetIdle,
            global::Exa.WebsetPausedEvent? websetPaused,
            global::Exa.WebsetItemCreatedEvent? websetItemCreated,
            global::Exa.WebsetItemEnrichedEvent? websetItemEnriched,
            global::Exa.WebsetSearchCreatedEvent? websetSearchCreated,
            global::Exa.WebsetSearchUpdatedEvent? websetSearchUpdated,
            global::Exa.WebsetSearchCanceledEvent? websetSearchCanceled,
            global::Exa.WebsetSearchCompletedEvent? websetSearchCompleted,
            global::Exa.ImportCreatedEvent? importCreated,
            global::Exa.ImportCompletedEvent? importCompleted,
            global::Exa.MonitorCreatedEvent? monitorCreated,
            global::Exa.MonitorUpdatedEvent? monitorUpdated,
            global::Exa.MonitorDeletedEvent? monitorDeleted,
            global::Exa.MonitorRunCreatedEvent? monitorRunCreated,
            global::Exa.MonitorRunCompletedEvent? monitorRunCompleted
            )
        {
            Type = type;

            WebsetCreated = websetCreated;
            WebsetDeleted = websetDeleted;
            WebsetIdle = websetIdle;
            WebsetPaused = websetPaused;
            WebsetItemCreated = websetItemCreated;
            WebsetItemEnriched = websetItemEnriched;
            WebsetSearchCreated = websetSearchCreated;
            WebsetSearchUpdated = websetSearchUpdated;
            WebsetSearchCanceled = websetSearchCanceled;
            WebsetSearchCompleted = websetSearchCompleted;
            ImportCreated = importCreated;
            ImportCompleted = importCompleted;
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
            MonitorCreated as object ??
            ImportCompleted as object ??
            ImportCreated as object ??
            WebsetSearchCompleted as object ??
            WebsetSearchCanceled as object ??
            WebsetSearchUpdated as object ??
            WebsetSearchCreated as object ??
            WebsetItemEnriched as object ??
            WebsetItemCreated as object ??
            WebsetPaused as object ??
            WebsetIdle as object ??
            WebsetDeleted as object ??
            WebsetCreated as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            WebsetCreated?.ToString() ??
            WebsetDeleted?.ToString() ??
            WebsetIdle?.ToString() ??
            WebsetPaused?.ToString() ??
            WebsetItemCreated?.ToString() ??
            WebsetItemEnriched?.ToString() ??
            WebsetSearchCreated?.ToString() ??
            WebsetSearchUpdated?.ToString() ??
            WebsetSearchCanceled?.ToString() ??
            WebsetSearchCompleted?.ToString() ??
            ImportCreated?.ToString() ??
            ImportCompleted?.ToString() ??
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
            return IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && IsMonitorDeleted && !IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && IsMonitorRunCreated && !IsMonitorRunCompleted || !IsWebsetCreated && !IsWebsetDeleted && !IsWebsetIdle && !IsWebsetPaused && !IsWebsetItemCreated && !IsWebsetItemEnriched && !IsWebsetSearchCreated && !IsWebsetSearchUpdated && !IsWebsetSearchCanceled && !IsWebsetSearchCompleted && !IsImportCreated && !IsImportCompleted && !IsMonitorCreated && !IsMonitorUpdated && !IsMonitorDeleted && !IsMonitorRunCreated && IsMonitorRunCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Exa.WebsetCreatedEvent, TResult>? websetCreated = null,
            global::System.Func<global::Exa.WebsetDeletedEvent, TResult>? websetDeleted = null,
            global::System.Func<global::Exa.WebsetIdleEvent, TResult>? websetIdle = null,
            global::System.Func<global::Exa.WebsetPausedEvent, TResult>? websetPaused = null,
            global::System.Func<global::Exa.WebsetItemCreatedEvent, TResult>? websetItemCreated = null,
            global::System.Func<global::Exa.WebsetItemEnrichedEvent, TResult>? websetItemEnriched = null,
            global::System.Func<global::Exa.WebsetSearchCreatedEvent, TResult>? websetSearchCreated = null,
            global::System.Func<global::Exa.WebsetSearchUpdatedEvent, TResult>? websetSearchUpdated = null,
            global::System.Func<global::Exa.WebsetSearchCanceledEvent, TResult>? websetSearchCanceled = null,
            global::System.Func<global::Exa.WebsetSearchCompletedEvent, TResult>? websetSearchCompleted = null,
            global::System.Func<global::Exa.ImportCreatedEvent, TResult>? importCreated = null,
            global::System.Func<global::Exa.ImportCompletedEvent, TResult>? importCompleted = null,
            global::System.Func<global::Exa.MonitorCreatedEvent, TResult>? monitorCreated = null,
            global::System.Func<global::Exa.MonitorUpdatedEvent, TResult>? monitorUpdated = null,
            global::System.Func<global::Exa.MonitorDeletedEvent, TResult>? monitorDeleted = null,
            global::System.Func<global::Exa.MonitorRunCreatedEvent, TResult>? monitorRunCreated = null,
            global::System.Func<global::Exa.MonitorRunCompletedEvent, TResult>? monitorRunCompleted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (WebsetCreated is { } __value0 && websetCreated != null)
            {
                return websetCreated(__value0);
            }
            else if (WebsetDeleted is { } __value1 && websetDeleted != null)
            {
                return websetDeleted(__value1);
            }
            else if (WebsetIdle is { } __value2 && websetIdle != null)
            {
                return websetIdle(__value2);
            }
            else if (WebsetPaused is { } __value3 && websetPaused != null)
            {
                return websetPaused(__value3);
            }
            else if (WebsetItemCreated is { } __value4 && websetItemCreated != null)
            {
                return websetItemCreated(__value4);
            }
            else if (WebsetItemEnriched is { } __value5 && websetItemEnriched != null)
            {
                return websetItemEnriched(__value5);
            }
            else if (WebsetSearchCreated is { } __value6 && websetSearchCreated != null)
            {
                return websetSearchCreated(__value6);
            }
            else if (WebsetSearchUpdated is { } __value7 && websetSearchUpdated != null)
            {
                return websetSearchUpdated(__value7);
            }
            else if (WebsetSearchCanceled is { } __value8 && websetSearchCanceled != null)
            {
                return websetSearchCanceled(__value8);
            }
            else if (WebsetSearchCompleted is { } __value9 && websetSearchCompleted != null)
            {
                return websetSearchCompleted(__value9);
            }
            else if (ImportCreated is { } __value10 && importCreated != null)
            {
                return importCreated(__value10);
            }
            else if (ImportCompleted is { } __value11 && importCompleted != null)
            {
                return importCompleted(__value11);
            }
            else if (MonitorCreated is { } __value12 && monitorCreated != null)
            {
                return monitorCreated(__value12);
            }
            else if (MonitorUpdated is { } __value13 && monitorUpdated != null)
            {
                return monitorUpdated(__value13);
            }
            else if (MonitorDeleted is { } __value14 && monitorDeleted != null)
            {
                return monitorDeleted(__value14);
            }
            else if (MonitorRunCreated is { } __value15 && monitorRunCreated != null)
            {
                return monitorRunCreated(__value15);
            }
            else if (MonitorRunCompleted is { } __value16 && monitorRunCompleted != null)
            {
                return monitorRunCompleted(__value16);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Exa.WebsetCreatedEvent>? websetCreated = null,

            global::System.Action<global::Exa.WebsetDeletedEvent>? websetDeleted = null,

            global::System.Action<global::Exa.WebsetIdleEvent>? websetIdle = null,

            global::System.Action<global::Exa.WebsetPausedEvent>? websetPaused = null,

            global::System.Action<global::Exa.WebsetItemCreatedEvent>? websetItemCreated = null,

            global::System.Action<global::Exa.WebsetItemEnrichedEvent>? websetItemEnriched = null,

            global::System.Action<global::Exa.WebsetSearchCreatedEvent>? websetSearchCreated = null,

            global::System.Action<global::Exa.WebsetSearchUpdatedEvent>? websetSearchUpdated = null,

            global::System.Action<global::Exa.WebsetSearchCanceledEvent>? websetSearchCanceled = null,

            global::System.Action<global::Exa.WebsetSearchCompletedEvent>? websetSearchCompleted = null,

            global::System.Action<global::Exa.ImportCreatedEvent>? importCreated = null,

            global::System.Action<global::Exa.ImportCompletedEvent>? importCompleted = null,

            global::System.Action<global::Exa.MonitorCreatedEvent>? monitorCreated = null,

            global::System.Action<global::Exa.MonitorUpdatedEvent>? monitorUpdated = null,

            global::System.Action<global::Exa.MonitorDeletedEvent>? monitorDeleted = null,

            global::System.Action<global::Exa.MonitorRunCreatedEvent>? monitorRunCreated = null,

            global::System.Action<global::Exa.MonitorRunCompletedEvent>? monitorRunCompleted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (WebsetCreated is { } __value0)
            {
                websetCreated?.Invoke(__value0);
            }
            else if (WebsetDeleted is { } __value1)
            {
                websetDeleted?.Invoke(__value1);
            }
            else if (WebsetIdle is { } __value2)
            {
                websetIdle?.Invoke(__value2);
            }
            else if (WebsetPaused is { } __value3)
            {
                websetPaused?.Invoke(__value3);
            }
            else if (WebsetItemCreated is { } __value4)
            {
                websetItemCreated?.Invoke(__value4);
            }
            else if (WebsetItemEnriched is { } __value5)
            {
                websetItemEnriched?.Invoke(__value5);
            }
            else if (WebsetSearchCreated is { } __value6)
            {
                websetSearchCreated?.Invoke(__value6);
            }
            else if (WebsetSearchUpdated is { } __value7)
            {
                websetSearchUpdated?.Invoke(__value7);
            }
            else if (WebsetSearchCanceled is { } __value8)
            {
                websetSearchCanceled?.Invoke(__value8);
            }
            else if (WebsetSearchCompleted is { } __value9)
            {
                websetSearchCompleted?.Invoke(__value9);
            }
            else if (ImportCreated is { } __value10)
            {
                importCreated?.Invoke(__value10);
            }
            else if (ImportCompleted is { } __value11)
            {
                importCompleted?.Invoke(__value11);
            }
            else if (MonitorCreated is { } __value12)
            {
                monitorCreated?.Invoke(__value12);
            }
            else if (MonitorUpdated is { } __value13)
            {
                monitorUpdated?.Invoke(__value13);
            }
            else if (MonitorDeleted is { } __value14)
            {
                monitorDeleted?.Invoke(__value14);
            }
            else if (MonitorRunCreated is { } __value15)
            {
                monitorRunCreated?.Invoke(__value15);
            }
            else if (MonitorRunCompleted is { } __value16)
            {
                monitorRunCompleted?.Invoke(__value16);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Exa.WebsetCreatedEvent>? websetCreated = null,
            global::System.Action<global::Exa.WebsetDeletedEvent>? websetDeleted = null,
            global::System.Action<global::Exa.WebsetIdleEvent>? websetIdle = null,
            global::System.Action<global::Exa.WebsetPausedEvent>? websetPaused = null,
            global::System.Action<global::Exa.WebsetItemCreatedEvent>? websetItemCreated = null,
            global::System.Action<global::Exa.WebsetItemEnrichedEvent>? websetItemEnriched = null,
            global::System.Action<global::Exa.WebsetSearchCreatedEvent>? websetSearchCreated = null,
            global::System.Action<global::Exa.WebsetSearchUpdatedEvent>? websetSearchUpdated = null,
            global::System.Action<global::Exa.WebsetSearchCanceledEvent>? websetSearchCanceled = null,
            global::System.Action<global::Exa.WebsetSearchCompletedEvent>? websetSearchCompleted = null,
            global::System.Action<global::Exa.ImportCreatedEvent>? importCreated = null,
            global::System.Action<global::Exa.ImportCompletedEvent>? importCompleted = null,
            global::System.Action<global::Exa.MonitorCreatedEvent>? monitorCreated = null,
            global::System.Action<global::Exa.MonitorUpdatedEvent>? monitorUpdated = null,
            global::System.Action<global::Exa.MonitorDeletedEvent>? monitorDeleted = null,
            global::System.Action<global::Exa.MonitorRunCreatedEvent>? monitorRunCreated = null,
            global::System.Action<global::Exa.MonitorRunCompletedEvent>? monitorRunCompleted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (WebsetCreated is { } __value0)
            {
                websetCreated?.Invoke(__value0);
            }
            else if (WebsetDeleted is { } __value1)
            {
                websetDeleted?.Invoke(__value1);
            }
            else if (WebsetIdle is { } __value2)
            {
                websetIdle?.Invoke(__value2);
            }
            else if (WebsetPaused is { } __value3)
            {
                websetPaused?.Invoke(__value3);
            }
            else if (WebsetItemCreated is { } __value4)
            {
                websetItemCreated?.Invoke(__value4);
            }
            else if (WebsetItemEnriched is { } __value5)
            {
                websetItemEnriched?.Invoke(__value5);
            }
            else if (WebsetSearchCreated is { } __value6)
            {
                websetSearchCreated?.Invoke(__value6);
            }
            else if (WebsetSearchUpdated is { } __value7)
            {
                websetSearchUpdated?.Invoke(__value7);
            }
            else if (WebsetSearchCanceled is { } __value8)
            {
                websetSearchCanceled?.Invoke(__value8);
            }
            else if (WebsetSearchCompleted is { } __value9)
            {
                websetSearchCompleted?.Invoke(__value9);
            }
            else if (ImportCreated is { } __value10)
            {
                importCreated?.Invoke(__value10);
            }
            else if (ImportCompleted is { } __value11)
            {
                importCompleted?.Invoke(__value11);
            }
            else if (MonitorCreated is { } __value12)
            {
                monitorCreated?.Invoke(__value12);
            }
            else if (MonitorUpdated is { } __value13)
            {
                monitorUpdated?.Invoke(__value13);
            }
            else if (MonitorDeleted is { } __value14)
            {
                monitorDeleted?.Invoke(__value14);
            }
            else if (MonitorRunCreated is { } __value15)
            {
                monitorRunCreated?.Invoke(__value15);
            }
            else if (MonitorRunCompleted is { } __value16)
            {
                monitorRunCompleted?.Invoke(__value16);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                WebsetCreated,
                typeof(global::Exa.WebsetCreatedEvent),
                WebsetDeleted,
                typeof(global::Exa.WebsetDeletedEvent),
                WebsetIdle,
                typeof(global::Exa.WebsetIdleEvent),
                WebsetPaused,
                typeof(global::Exa.WebsetPausedEvent),
                WebsetItemCreated,
                typeof(global::Exa.WebsetItemCreatedEvent),
                WebsetItemEnriched,
                typeof(global::Exa.WebsetItemEnrichedEvent),
                WebsetSearchCreated,
                typeof(global::Exa.WebsetSearchCreatedEvent),
                WebsetSearchUpdated,
                typeof(global::Exa.WebsetSearchUpdatedEvent),
                WebsetSearchCanceled,
                typeof(global::Exa.WebsetSearchCanceledEvent),
                WebsetSearchCompleted,
                typeof(global::Exa.WebsetSearchCompletedEvent),
                ImportCreated,
                typeof(global::Exa.ImportCreatedEvent),
                ImportCompleted,
                typeof(global::Exa.ImportCompletedEvent),
                MonitorCreated,
                typeof(global::Exa.MonitorCreatedEvent),
                MonitorUpdated,
                typeof(global::Exa.MonitorUpdatedEvent),
                MonitorDeleted,
                typeof(global::Exa.MonitorDeletedEvent),
                MonitorRunCreated,
                typeof(global::Exa.MonitorRunCreatedEvent),
                MonitorRunCompleted,
                typeof(global::Exa.MonitorRunCompletedEvent),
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
        public bool Equals(Event other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetCreatedEvent?>.Default.Equals(WebsetCreated, other.WebsetCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetDeletedEvent?>.Default.Equals(WebsetDeleted, other.WebsetDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetIdleEvent?>.Default.Equals(WebsetIdle, other.WebsetIdle) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetPausedEvent?>.Default.Equals(WebsetPaused, other.WebsetPaused) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetItemCreatedEvent?>.Default.Equals(WebsetItemCreated, other.WebsetItemCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetItemEnrichedEvent?>.Default.Equals(WebsetItemEnriched, other.WebsetItemEnriched) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetSearchCreatedEvent?>.Default.Equals(WebsetSearchCreated, other.WebsetSearchCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetSearchUpdatedEvent?>.Default.Equals(WebsetSearchUpdated, other.WebsetSearchUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetSearchCanceledEvent?>.Default.Equals(WebsetSearchCanceled, other.WebsetSearchCanceled) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.WebsetSearchCompletedEvent?>.Default.Equals(WebsetSearchCompleted, other.WebsetSearchCompleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.ImportCreatedEvent?>.Default.Equals(ImportCreated, other.ImportCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.ImportCompletedEvent?>.Default.Equals(ImportCompleted, other.ImportCompleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorCreatedEvent?>.Default.Equals(MonitorCreated, other.MonitorCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorUpdatedEvent?>.Default.Equals(MonitorUpdated, other.MonitorUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorDeletedEvent?>.Default.Equals(MonitorDeleted, other.MonitorDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorRunCreatedEvent?>.Default.Equals(MonitorRunCreated, other.MonitorRunCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Exa.MonitorRunCompletedEvent?>.Default.Equals(MonitorRunCompleted, other.MonitorRunCompleted)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Event obj1, Event obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Event>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Event obj1, Event obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Event o && Equals(o);
        }
    }
}
