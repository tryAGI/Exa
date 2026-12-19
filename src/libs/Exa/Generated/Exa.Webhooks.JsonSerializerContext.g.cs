
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.OneOf<global::Exa.WebsetItemPersonProperties, global::Exa.WebsetItemCompanyProperties, global::Exa.WebsetItemArticleProperties, global::Exa.WebsetItemResearchPaperProperties, global::Exa.WebsetItemCustomProperties>), TypeInfoPropertyName = "WebsetItemCustomProperties_976e7369ebb8440c")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.OneOf<global::Exa.WebsetItemPersonProperties, global::Exa.WebsetItemCompanyProperties, global::Exa.WebsetItemArticleProperties, global::Exa.WebsetItemResearchPaperProperties, global::Exa.WebsetItemCustomProperties>?), TypeInfoPropertyName = "WebsetItemCustomProperties_2a7882e053a7bb38")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Entity), TypeInfoPropertyName = "Entity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.CompanyEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.PersonEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ArticleEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ResearchPaperEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.CustomEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetEnrichmentFormat), TypeInfoPropertyName = "WebsetEnrichmentFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchBehavior), TypeInfoPropertyName = "WebsetSearchBehavior2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorCadence))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorBehavior))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorBehaviorConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.MonitorBehaviorConfigCriteriaItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorBehaviorConfigCriteriaItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.CreateWebhookParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.EventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventType), TypeInfoPropertyName = "EventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.UpdateWebhookParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Webset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetStatus), TypeInfoPropertyName = "WebsetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetSearch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.Import>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Import))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetEnrichment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetEnrichment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.Monitor>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Monitor))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetExclude>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetExclude))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetExcludeSource), TypeInfoPropertyName = "WebsetExcludeSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchStatus), TypeInfoPropertyName = "WebsetSearchStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetSearchCriteriaItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchCriteriaItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetSearchExcludeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchExcludeItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchExcludeItemSource), TypeInfoPropertyName = "WebsetSearchExcludeItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetSearchScopeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchScopeItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchScopeItemSource), TypeInfoPropertyName = "WebsetSearchScopeItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchScopeItemRelationship))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchProgress))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchRecall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchRecallExpected))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchRecallExpectedConfidence), TypeInfoPropertyName = "WebsetSearchRecallExpectedConfidence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchRecallExpectedBounds))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchCostDollars))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchCanceledReason), TypeInfoPropertyName = "WebsetSearchCanceledReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportObject), TypeInfoPropertyName = "ImportObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportStatus), TypeInfoPropertyName = "ImportStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportFormat), TypeInfoPropertyName = "ImportFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportFailedReason), TypeInfoPropertyName = "ImportFailedReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetEnrichmentStatus), TypeInfoPropertyName = "WebsetEnrichmentStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetEnrichmentOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetEnrichmentOption))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorObject), TypeInfoPropertyName = "MonitorObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorStatus), TypeInfoPropertyName = "MonitorStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRunObject), TypeInfoPropertyName = "MonitorRunObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRunStatus), TypeInfoPropertyName = "MonitorRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRunType), TypeInfoPropertyName = "MonitorRunType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemSource), TypeInfoPropertyName = "WebsetItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonProperties))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCompanyProperties))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemArticleProperties))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemResearchPaperProperties))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCustomProperties))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetItemEvaluation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemEvaluation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.EnrichmentResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EnrichmentResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPerson))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonCompany))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItemDates))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItemCompany))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItemDates))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItemInstitution))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCompanyPropertiesCompany))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCompanyPropertiesCompanyHeadquarters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCompanyPropertiesCompanyFinancials))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCompanyPropertiesCompanyFinancialsFundingLatestRound))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCompanyPropertiesCompanyWebTraffic))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemArticlePropertiesArticle))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemResearchPaperPropertiesResearchPaper))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemCustomPropertiesCustom))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemEvaluationSatisfied), TypeInfoPropertyName = "WebsetItemEvaluationSatisfied2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.WebsetItemEvaluationReference>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemEvaluationReference))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EnrichmentResultStatus), TypeInfoPropertyName = "EnrichmentResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.EnrichmentResultReference>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EnrichmentResultReference))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Webhook))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebhookStatus), TypeInfoPropertyName = "WebhookStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ListWebhooksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Exa.Webhook>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Event), TypeInfoPropertyName = "Event2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetCreatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetDeletedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetIdleEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetPausedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetItemCreatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetItemEnrichedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetSearchCreatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetSearchUpdatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetSearchCanceledEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventWebsetSearchCompletedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventImportCreatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventImportCompletedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventMonitorCreatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventMonitorUpdatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventMonitorDeletedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventMonitorRunCreatedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventMonitorRunCompletedEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventDiscriminatorType), TypeInfoPropertyName = "EventDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Entity?), TypeInfoPropertyName = "NullableEntity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetEnrichmentFormat?), TypeInfoPropertyName = "NullableWebsetEnrichmentFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchBehavior?), TypeInfoPropertyName = "NullableWebsetSearchBehavior2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventType?), TypeInfoPropertyName = "NullableEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetStatus?), TypeInfoPropertyName = "NullableWebsetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetExcludeSource?), TypeInfoPropertyName = "NullableWebsetExcludeSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchStatus?), TypeInfoPropertyName = "NullableWebsetSearchStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchExcludeItemSource?), TypeInfoPropertyName = "NullableWebsetSearchExcludeItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchScopeItemSource?), TypeInfoPropertyName = "NullableWebsetSearchScopeItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchRecallExpectedConfidence?), TypeInfoPropertyName = "NullableWebsetSearchRecallExpectedConfidence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetSearchCanceledReason?), TypeInfoPropertyName = "NullableWebsetSearchCanceledReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportObject?), TypeInfoPropertyName = "NullableImportObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportStatus?), TypeInfoPropertyName = "NullableImportStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportFormat?), TypeInfoPropertyName = "NullableImportFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.ImportFailedReason?), TypeInfoPropertyName = "NullableImportFailedReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetEnrichmentStatus?), TypeInfoPropertyName = "NullableWebsetEnrichmentStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorObject?), TypeInfoPropertyName = "NullableMonitorObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorStatus?), TypeInfoPropertyName = "NullableMonitorStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRunObject?), TypeInfoPropertyName = "NullableMonitorRunObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRunStatus?), TypeInfoPropertyName = "NullableMonitorRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.MonitorRunType?), TypeInfoPropertyName = "NullableMonitorRunType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemSource?), TypeInfoPropertyName = "NullableWebsetItemSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebsetItemEvaluationSatisfied?), TypeInfoPropertyName = "NullableWebsetItemEvaluationSatisfied2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EnrichmentResultStatus?), TypeInfoPropertyName = "NullableEnrichmentResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.WebhookStatus?), TypeInfoPropertyName = "NullableWebhookStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.Event?), TypeInfoPropertyName = "NullableEvent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Exa.EventDiscriminatorType?), TypeInfoPropertyName = "NullableEventDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.MonitorBehaviorConfigCriteriaItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.EventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetSearch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.Import>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetEnrichment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.Monitor>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetExclude>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetSearchCriteriaItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetSearchExcludeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetSearchScopeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetEnrichmentOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetItemEvaluation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.EnrichmentResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.WebsetItemEvaluationReference>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.EnrichmentResultReference>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Exa.Webhook>))]
    internal sealed partial class WebhooksSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WebhooksSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static WebhooksSourceGenerationContext Default { get; } = new(DefaultOptions);

        private WebhooksSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Exa.JsonConverters.EntityJsonConverter());
            options.Converters.Add(new global::Exa.JsonConverters.EventJsonConverter());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<global::Exa.WebsetItemPersonProperties, global::Exa.WebsetItemCompanyProperties, global::Exa.WebsetItemArticleProperties, global::Exa.WebsetItemResearchPaperProperties, global::Exa.WebsetItemCustomProperties>());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<global::Exa.CompanyEntity, global::Exa.PersonEntity, global::Exa.ArticleEntity, global::Exa.ResearchPaperEntity, global::Exa.CustomEntity>());
            options.Converters.Add(new global::Exa.JsonConverters.OneOfJsonConverter<global::Exa.WebsetItemPersonProperties, global::Exa.WebsetItemCompanyProperties, global::Exa.WebsetItemArticleProperties, global::Exa.WebsetItemResearchPaperProperties, global::Exa.WebsetItemCustomProperties>());
            options.Converters.Add(new global::Exa.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Exa.WebsetEnrichmentFormat)

                    || typeToConvert == typeof(global::Exa.WebsetEnrichmentFormat?)

                    || typeToConvert == typeof(global::Exa.WebsetSearchBehavior)

                    || typeToConvert == typeof(global::Exa.WebsetSearchBehavior?)

                    || typeToConvert == typeof(global::Exa.EventType)

                    || typeToConvert == typeof(global::Exa.EventType?)

                    || typeToConvert == typeof(global::Exa.WebsetStatus)

                    || typeToConvert == typeof(global::Exa.WebsetStatus?)

                    || typeToConvert == typeof(global::Exa.WebsetExcludeSource)

                    || typeToConvert == typeof(global::Exa.WebsetExcludeSource?)

                    || typeToConvert == typeof(global::Exa.WebsetSearchStatus)

                    || typeToConvert == typeof(global::Exa.WebsetSearchStatus?)

                    || typeToConvert == typeof(global::Exa.WebsetSearchExcludeItemSource)

                    || typeToConvert == typeof(global::Exa.WebsetSearchExcludeItemSource?)

                    || typeToConvert == typeof(global::Exa.WebsetSearchScopeItemSource)

                    || typeToConvert == typeof(global::Exa.WebsetSearchScopeItemSource?)

                    || typeToConvert == typeof(global::Exa.WebsetSearchRecallExpectedConfidence)

                    || typeToConvert == typeof(global::Exa.WebsetSearchRecallExpectedConfidence?)

                    || typeToConvert == typeof(global::Exa.WebsetSearchCanceledReason)

                    || typeToConvert == typeof(global::Exa.WebsetSearchCanceledReason?)

                    || typeToConvert == typeof(global::Exa.ImportObject)

                    || typeToConvert == typeof(global::Exa.ImportObject?)

                    || typeToConvert == typeof(global::Exa.ImportStatus)

                    || typeToConvert == typeof(global::Exa.ImportStatus?)

                    || typeToConvert == typeof(global::Exa.ImportFormat)

                    || typeToConvert == typeof(global::Exa.ImportFormat?)

                    || typeToConvert == typeof(global::Exa.ImportFailedReason)

                    || typeToConvert == typeof(global::Exa.ImportFailedReason?)

                    || typeToConvert == typeof(global::Exa.WebsetEnrichmentStatus)

                    || typeToConvert == typeof(global::Exa.WebsetEnrichmentStatus?)

                    || typeToConvert == typeof(global::Exa.MonitorObject)

                    || typeToConvert == typeof(global::Exa.MonitorObject?)

                    || typeToConvert == typeof(global::Exa.MonitorStatus)

                    || typeToConvert == typeof(global::Exa.MonitorStatus?)

                    || typeToConvert == typeof(global::Exa.MonitorRunObject)

                    || typeToConvert == typeof(global::Exa.MonitorRunObject?)

                    || typeToConvert == typeof(global::Exa.MonitorRunStatus)

                    || typeToConvert == typeof(global::Exa.MonitorRunStatus?)

                    || typeToConvert == typeof(global::Exa.MonitorRunType)

                    || typeToConvert == typeof(global::Exa.MonitorRunType?)

                    || typeToConvert == typeof(global::Exa.WebsetItemSource)

                    || typeToConvert == typeof(global::Exa.WebsetItemSource?)

                    || typeToConvert == typeof(global::Exa.WebsetItemEvaluationSatisfied)

                    || typeToConvert == typeof(global::Exa.WebsetItemEvaluationSatisfied?)

                    || typeToConvert == typeof(global::Exa.EnrichmentResultStatus)

                    || typeToConvert == typeof(global::Exa.EnrichmentResultStatus?)

                    || typeToConvert == typeof(global::Exa.WebhookStatus)

                    || typeToConvert == typeof(global::Exa.WebhookStatus?)

                    || typeToConvert == typeof(global::Exa.EventDiscriminatorType)

                    || typeToConvert == typeof(global::Exa.EventDiscriminatorType?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Exa.WebsetEnrichmentFormat))
                {
                    return new global::Exa.JsonConverters.WebsetEnrichmentFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetEnrichmentFormat?))
                {
                    return new global::Exa.JsonConverters.WebsetEnrichmentFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchBehavior))
                {
                    return new global::Exa.JsonConverters.WebsetSearchBehaviorJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchBehavior?))
                {
                    return new global::Exa.JsonConverters.WebsetSearchBehaviorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.EventType))
                {
                    return new global::Exa.JsonConverters.EventTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.EventType?))
                {
                    return new global::Exa.JsonConverters.EventTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetStatus))
                {
                    return new global::Exa.JsonConverters.WebsetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetStatus?))
                {
                    return new global::Exa.JsonConverters.WebsetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetExcludeSource))
                {
                    return new global::Exa.JsonConverters.WebsetExcludeSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetExcludeSource?))
                {
                    return new global::Exa.JsonConverters.WebsetExcludeSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchStatus))
                {
                    return new global::Exa.JsonConverters.WebsetSearchStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchStatus?))
                {
                    return new global::Exa.JsonConverters.WebsetSearchStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchExcludeItemSource))
                {
                    return new global::Exa.JsonConverters.WebsetSearchExcludeItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchExcludeItemSource?))
                {
                    return new global::Exa.JsonConverters.WebsetSearchExcludeItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchScopeItemSource))
                {
                    return new global::Exa.JsonConverters.WebsetSearchScopeItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchScopeItemSource?))
                {
                    return new global::Exa.JsonConverters.WebsetSearchScopeItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchRecallExpectedConfidence))
                {
                    return new global::Exa.JsonConverters.WebsetSearchRecallExpectedConfidenceJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchRecallExpectedConfidence?))
                {
                    return new global::Exa.JsonConverters.WebsetSearchRecallExpectedConfidenceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchCanceledReason))
                {
                    return new global::Exa.JsonConverters.WebsetSearchCanceledReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetSearchCanceledReason?))
                {
                    return new global::Exa.JsonConverters.WebsetSearchCanceledReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportObject))
                {
                    return new global::Exa.JsonConverters.ImportObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportObject?))
                {
                    return new global::Exa.JsonConverters.ImportObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportStatus))
                {
                    return new global::Exa.JsonConverters.ImportStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportStatus?))
                {
                    return new global::Exa.JsonConverters.ImportStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportFormat))
                {
                    return new global::Exa.JsonConverters.ImportFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportFormat?))
                {
                    return new global::Exa.JsonConverters.ImportFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportFailedReason))
                {
                    return new global::Exa.JsonConverters.ImportFailedReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.ImportFailedReason?))
                {
                    return new global::Exa.JsonConverters.ImportFailedReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetEnrichmentStatus))
                {
                    return new global::Exa.JsonConverters.WebsetEnrichmentStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetEnrichmentStatus?))
                {
                    return new global::Exa.JsonConverters.WebsetEnrichmentStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorObject))
                {
                    return new global::Exa.JsonConverters.MonitorObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorObject?))
                {
                    return new global::Exa.JsonConverters.MonitorObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorStatus))
                {
                    return new global::Exa.JsonConverters.MonitorStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorStatus?))
                {
                    return new global::Exa.JsonConverters.MonitorStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorRunObject))
                {
                    return new global::Exa.JsonConverters.MonitorRunObjectJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorRunObject?))
                {
                    return new global::Exa.JsonConverters.MonitorRunObjectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorRunStatus))
                {
                    return new global::Exa.JsonConverters.MonitorRunStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorRunStatus?))
                {
                    return new global::Exa.JsonConverters.MonitorRunStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorRunType))
                {
                    return new global::Exa.JsonConverters.MonitorRunTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.MonitorRunType?))
                {
                    return new global::Exa.JsonConverters.MonitorRunTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetItemSource))
                {
                    return new global::Exa.JsonConverters.WebsetItemSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetItemSource?))
                {
                    return new global::Exa.JsonConverters.WebsetItemSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetItemEvaluationSatisfied))
                {
                    return new global::Exa.JsonConverters.WebsetItemEvaluationSatisfiedJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebsetItemEvaluationSatisfied?))
                {
                    return new global::Exa.JsonConverters.WebsetItemEvaluationSatisfiedNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.EnrichmentResultStatus))
                {
                    return new global::Exa.JsonConverters.EnrichmentResultStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.EnrichmentResultStatus?))
                {
                    return new global::Exa.JsonConverters.EnrichmentResultStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebhookStatus))
                {
                    return new global::Exa.JsonConverters.WebhookStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.WebhookStatus?))
                {
                    return new global::Exa.JsonConverters.WebhookStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.EventDiscriminatorType))
                {
                    return new global::Exa.JsonConverters.EventDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Exa.EventDiscriminatorType?))
                {
                    return new global::Exa.JsonConverters.EventDiscriminatorTypeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new WebhooksSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}