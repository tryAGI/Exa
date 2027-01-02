
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptions? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestCategory? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<string, global::Exa.SearchRequestUserLocationVariant1Variant2, global::Exa.SearchRequestUserLocationVariant1Variant3>? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestUserLocationVariant1Variant2? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestUserLocationVariant1Variant3? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestCompliance? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestOutputSchema? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OutputSchemaText? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OutputSchemaObject? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestOutputSchemaDiscriminator? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestOutputSchemaDiscriminatorType? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionsInput? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchRequestContextVariant1>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchRequestContextVariant1? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.JsonValue? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.JsonValue?>? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.ContentsOptionsTextVariant1>? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsTextVariant1? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsTextVariant1Verbosity? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ContentsOptionsTextVariant1IncludeSectionsVariant1Item>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsTextVariant1IncludeSectionsVariant1Item? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ContentsOptionsTextVariant1ExcludeSectionsVariant1Item>? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsTextVariant1ExcludeSectionsVariant1Item? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.ContentsOptionsHighlightsVariant1>? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsHighlightsVariant1? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsHighlightsVariant1Verbosity? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsSummary? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsExtras? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.ContentsOptionsContextVariant1>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsContextVariant1? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsOptionsLivecrawl? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<string, global::System.Collections.Generic.IList<string>>? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionQuestion>? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionQuestion? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionNoulQuestion? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionChoiceQuestion? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionScoreQuestion? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionQuestionDiscriminator? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionQuestionDiscriminatorType? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionNoulQuestionCriteria? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequest? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestCompliance? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.ContentsRequestTextVariant1>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestTextVariant1? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestTextVariant1Verbosity? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ContentsRequestTextVariant1IncludeSectionsVariant1Item>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestTextVariant1IncludeSectionsVariant1Item? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ContentsRequestTextVariant1ExcludeSectionsVariant1Item>? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestTextVariant1ExcludeSectionsVariant1Item? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.ContentsRequestHighlightsVariant1>? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestHighlightsVariant1? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestHighlightsVariant1Verbosity? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestSummary? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestExtras? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.ContentsRequestContextVariant1>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestContextVariant1? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsRequestLivecrawl? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerRequest? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerRequestModel? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<string, global::Exa.AnswerRequestUserLocationVariant1Variant2, global::Exa.AnswerRequestUserLocationVariant1Variant3>? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerRequestUserLocationVariant1Variant2? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerRequestUserLocationVariant1Variant3? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerRequestOutputSchema? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarRequest? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarRequestCategory? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateSearchMonitorParameters? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorSearch? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorTrigger? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaVariant1? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorWebhook? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContents? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsText>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsText? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsTextVerbosity? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorContentsTextIncludeSectionsVariant1Item>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsTextIncludeSectionsVariant1Item? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorContentsTextExcludeSectionsVariant1Item>? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsTextExcludeSectionsVariant1Item? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsHighlights>? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsHighlights? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsHighlightsVerbosity? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SummaryWithMaxTokensOptions>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SummaryWithMaxTokensOptions? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsExtras? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsContext>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsContext? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.SearchMonitorContentsLivecrawl?, string>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsLivecrawl? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaVariant1Discriminator? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaVariant1DiscriminatorType? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorWebhookEvent>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorWebhookEvent? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorParameters? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorParametersVariant1? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorParametersVariant2? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequest? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequestAction? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequestFilter? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequestFilterStatus? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParameters? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersStatus? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersSearch? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersTrigger? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersWebhook? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateSearchMonitorParametersWebhookEvent>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersWebhookEvent? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorParameters? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorParametersStatus? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorParametersWebhook? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateUrlMonitorParametersWebhookEvent>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorParametersWebhookEvent? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorTargetsParameters? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorTargetsParametersStatus? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorTargetsParametersWebhook? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorInstructionsParameters? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorInstructionsParametersStatus? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorInstructionsParametersWebhook? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateUrlMonitorInstructionsParametersWebhookEvent>? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateUrlMonitorInstructionsParametersWebhookEvent? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateAgentRunRequest? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentEffort? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateAgentRunRequestInput? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentDataSource>? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentDataSource? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentBudget? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateBatchRequest? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.BatchRequestItem>? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchRequestItem? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchRequestItemUrl? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateApiKeyRequest? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateApiKeyRequest? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.RotateApiKeyRequest? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamTextDeltaChunk? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AnswerStreamTextDeltaChunkChoice>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamTextDeltaChunkChoice? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamTextDeltaChunkChoiceDelta? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResponse? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisResponse? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultsResponse? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutput>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutput? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostDollarsOutput? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchDecisionsOutput? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchWarningOutput>? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchWarningOutput? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchNoticeOutput>? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchNoticeOutput? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutput? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ErrorResponse? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.X402PaymentChallenge? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.X402PaymentChallengeResource? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponse? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ContentsResponseStatuse>? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuse? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuseStatus? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuseSource? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuseError? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerResponse? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<string, global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>>? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AnswerResponseCitation>? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerResponseCitation? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResponse? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResult>? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResult? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultSubpage>? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultSubpage? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultEntitie>? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultEntitie? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutput? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutput? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutput? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultEntitieDiscriminator? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultEntitieDiscriminatorType? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtras? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultExtrasRichImageLink>? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtrasRichImageLink? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultExtrasRichLink>? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtrasRichLink? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultExtrasCodeBlock>? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtrasCodeBlock? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiValidationErrorResponse? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiValidationErrorObject? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ApiErrorDetail>? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiErrorDetail? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiErrorResponse? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiErrorObject? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateSearchMonitorResponse? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateSearchMonitorResponseStatus? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorSearchOutput? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorTriggerOutput? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaOutputVariant1? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorWebhookOutput? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorResponse? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorResponseStatus? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorResponseEnum? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorResponseEnumStatus? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateUrlMonitorResponseEnum2? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListSearchMonitorsResponse? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.OneOf<global::Exa.SearchMonitor, global::Exa.UrlMonitor>>? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.SearchMonitor, global::Exa.UrlMonitor>? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitor? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitor? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorStatus? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorStatus? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorEnum? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorEnumStatus? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorEnum2? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsResponse? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsResponseAction? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.TriggerSearchMonitorResponse? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListSearchMonitorRunsResponse? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun>>? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun>? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRun? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorRun? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunStatus? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutput? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunFailReason? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorRunOutputGroundingVariant1Item>? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutputGroundingVariant1Item? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorRunOutputGroundingVariant1ItemCitation>? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutputGroundingVariant1ItemCitation? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutputGroundingVariant1ItemConfidence? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorRunStatus? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlChangeOutput? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorRunFailReason? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.OneOf<global::Exa.UrlChangeOutputResultVariant1, global::Exa.UrlChangeOutputResultVariant2>>? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.UrlChangeOutputResultVariant1, global::Exa.UrlChangeOutputResultVariant2>? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlChangeOutputResultVariant1? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlChangeOutputResultVariant1Error? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlChangeOutputResultVariant2? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRun? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunStatus? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentStopReason? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunRequest? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentError? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunOutput? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentUsage? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentCostDollars? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunRequestInput? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentDataSourceOutput>? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentDataSourceOutput? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentBudgetOutput? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentErrorType? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentErrorCode? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentGrounding>? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentGrounding? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentCitation>? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentCitation? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentGroundingConfidence? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, int>? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunEvent? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunEventEvent? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentErrorResponse? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentApiKeyBudgetExceededResponse? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunList? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentRun>? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeleteAgentRunResponse? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunEventList? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentRunEvent>? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Batch? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchStatus? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchRequestCounts? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchList? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Batch>? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeletedBatch? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiKeyWithSecret? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiKeyPreviousSecret? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiKeyList? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ApiKey>? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ApiKey? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeletedApiKey? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Usage? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UsageRow>? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageRow? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageActor? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageUserActor? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageApiKeyActor? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UsageOtherActor? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Balance? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ExpiringBalance>? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ExpiringBalance? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Costs? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CostRow>? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostRow? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostsRunning? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsTeamInfo? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsTeamInfoConcurrency? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsTeamInfoLimits? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEvent? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorCreatedWebhookEvent? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorUpdatedWebhookEvent? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorDeletedWebhookEvent? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunCreatedWebhookEvent? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunCompletedWebhookEvent? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventDiscriminator? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventDiscriminatorType? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.SearchMonitorRunEventData, global::Exa.UrlMonitorRunEventData>? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunEventData? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorRunEventData? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunEventDataStatus? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunEventDataFailReason? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorRunEventDataStatus? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UrlMonitorRunEventDataFailReason? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamChunk? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamCitationsChunkOutput? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamCostChunkOutput? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamErrorChunkOutput? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamChunk? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutput? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutput? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamResultsChunkOutput? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamResetChunkOutput? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutput? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamErrorChunkOutput? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamChunkDiscriminator? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamChunkDiscriminatorType? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputSubpage>? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputSubpage? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputEntitie>? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputEntitie? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputEntitieDiscriminator? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputEntitieDiscriminatorType? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtras? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputExtrasRichImageLink>? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtrasRichImageLink? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputExtrasRichLink>? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtrasRichLink? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputExtrasCodeBlock>? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtrasCodeBlock? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputProperties? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesWorkforce? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesHeadquarters? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesFinancials? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesFinancialsFundingLatestRound? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesWebTraffic? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchCompanyEntityOutputPropertiesWebTrafficHistoryItem>? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesWebTrafficHistoryItem? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearch? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWork>? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWork? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWorkType? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcher>? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcher? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcherPerson? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputProperties? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItem>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItem? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItemDates? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItemCompany? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItem>? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItem? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItemDates? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItemInstitution? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesResearch? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWork>? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWork? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWorkType? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutputProperties? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutputPropertiesType? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPublicationEntityOutputPropertiesAuthor>? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutputPropertiesAuthor? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostDollarsOutputSearch? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostDollarsOutputContents? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionAnswerOutput>? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutput? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionNoulAnswerOutput? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionChoiceAnswerOutput? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionScoreAnswerOutput? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionRefusalOutput? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutputDiscriminator? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutputDiscriminatorType? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchSynthesisOutputOutputGroundingItem>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutputGroundingItem? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchSynthesisOutputOutputGroundingItemCitation>? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutputGroundingItemCitation? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutputGroundingItemConfidence? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamTextDeltaChunkOutputChoice>? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutputChoice? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutputChoiceDelta? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamTextDeltaChunkOutputChoiceDeltaCitation>? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutputChoiceDeltaCitation? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputGroundingItem>? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputGroundingItem? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputGroundingItemCitation>? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputGroundingItemCitation? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputGroundingItemConfidence? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputCitation>? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputCitation? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputChoice>? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputChoice? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputChoiceDelta? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputChoiceDeltaCitation>? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputChoiceDeltaCitation? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamDoneChunkOutputChoice>? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutputChoice? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutputChoiceDelta? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamDoneChunkOutputChoiceDeltaCitation>? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutputChoiceDeltaCitation? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamErrorChunkOutputError? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AnswerStreamCitationsChunkOutputCitation>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamCitationsChunkOutputCitation? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamErrorChunkOutputPayload? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamErrorChunkOutputPayloadError? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutput? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsOutputText>? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputText? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputTextVerbosity? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorContentsOutputTextIncludeSectionsVariant1Item>? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputTextIncludeSectionsVariant1Item? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorContentsOutputTextExcludeSectionsVariant1Item>? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputTextExcludeSectionsVariant1Item? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsOutputHighlights>? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputHighlights? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputHighlightsVerbosity? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SummaryWithMaxTokensOptionsOutput>? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SummaryWithMaxTokensOptionsOutput? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputExtras? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsOutputContext>? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputContext? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.SearchMonitorContentsOutputLivecrawl?, string>? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputLivecrawl? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OutputSchemaTextOutput? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaOutputVariant1Discriminator? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaOutputVariant1DiscriminatorType? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorWebhookOutputEvent>? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorWebhookOutputEvent? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParameters? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearch? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Entity? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateCriterionParameters>? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateCriterionParameters? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersSearchExcludeItem>? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchExcludeItem? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchExcludeItemSource? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersSearchScopeItem>? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchScopeItem? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchScopeItemSource? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchScopeItemRelationship? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersImportItem>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersImportItem? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersImportItemSource? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateEnrichmentParameters>? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateEnrichmentParameters? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersExcludeItem>? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersExcludeItem? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersExcludeItemSource? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CompanyEntity? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PersonEntity? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ArticleEntity? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ResearchPaperEntity? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CustomEntity? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichmentFormat? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateEnrichmentParametersOption>? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateEnrichmentParametersOption? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateWebsetRequest? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParameters? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetSearchParametersExcludeItem>? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersExcludeItem? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersExcludeItemSource? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetSearchParametersScopeItem>? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersScopeItem? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersScopeItemSource? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersScopeItemRelationship? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchBehavior? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateEnrichmentParameters? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateEnrichmentParametersOption>? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateEnrichmentParametersOption? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetParameters? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetParametersSearch? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateMonitorParameters? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorCadence? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorBehavior? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorBehaviorConfig? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.MonitorBehaviorConfigCriteriaItem>? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorBehaviorConfigCriteriaItem? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateMonitor? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateMonitorStatus? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParameters? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1Format? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1Csv? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateImport? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebhookParameters? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EventType>? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventType? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateWebhookParameters? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Webset? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetStatus? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearch>? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearch? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Import>? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Import? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetEnrichment>? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichment? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Monitor>? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Monitor? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetExclude>? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetExclude? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetExcludeSource? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchStatus? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearchCriteriaItem>? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCriteriaItem? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearchExcludeItem>? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchExcludeItem? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchExcludeItemSource? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearchScopeItem>? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchScopeItem? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchScopeItemSource? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchScopeItemRelationship? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchProgress? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecall? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecallExpected? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecallExpectedConfidence? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecallExpectedBounds? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCostDollars? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCanceledReason? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportObject? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportStatus? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportFormat? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportFailedReason? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichmentStatus? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetEnrichmentOption>? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichmentOption? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorObject? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorStatus? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRun? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunObject? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunStatus? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunType? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebsetsResponse? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Webset>? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetWebsetResponse? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetWebsetResponseVariant2? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItem>? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItem? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemSource? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonProperties? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyProperties? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemArticleProperties? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemResearchPaperProperties? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCustomProperties? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemEvaluation>? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEvaluation? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EnrichmentResult>? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EnrichmentResult? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPerson? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonCompany? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem>? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItemDates? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItemCompany? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem>? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItemDates? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItemInstitution? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompany? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyHeadquarters? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyFinancials? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyFinancialsFundingLatestRound? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyWebTraffic? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemArticlePropertiesArticle? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemResearchPaperPropertiesResearchPaper? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCustomPropertiesCustom? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEvaluationSatisfied? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemEvaluationReference>? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEvaluationReference? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EnrichmentResultStatus? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EnrichmentResultReference>? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EnrichmentResultReference? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebsetItemResponse? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponse? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseSearch? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.CompanyEntity, global::Exa.PersonEntity, global::Exa.ArticleEntity, global::Exa.ResearchPaperEntity, global::Exa.CustomEntity>? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.PreviewWebsetResponseSearchCriteriaItem>? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseSearchCriteriaItem? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.PreviewWebsetResponseEnrichment>? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseEnrichment? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseEnrichmentFormat? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.PreviewWebsetResponseEnrichmentOption>? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseEnrichmentOption? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemPreview>? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPreview? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListMonitorsResponse? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListMonitorRunsResponse? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.MonitorRun>? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponse? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseObject? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseStatus? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseFormat? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseFailedReason? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListImportsResponse? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Webhook? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebhookStatus? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebhooksResponse? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Webhook>? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebhookAttemptsResponse? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebhookAttempt>? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebhookAttempt? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListEventsResponse? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Event>? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Event? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetCreatedEvent? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetDeletedEvent? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetIdleEvent? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetPausedEvent? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCreatedEvent? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEnrichedEvent? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCreatedEvent? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchUpdatedEvent? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCanceledEvent? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCompletedEvent? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportCreatedEvent? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportCompletedEvent? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorCreatedEvent? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorUpdatedEvent? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorDeletedEvent? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunCreatedEvent? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunCompletedEvent? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventDiscriminator? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventDiscriminatorType? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.CreateSearchMonitorParameters, global::Exa.CreateUrlMonitorParameters>? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListMonitorsStatus? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateAgentRunAccept? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListAgentRunEventsAccept? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateBatchExaBeta? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListBatchesExaBeta? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetBatchExaBeta? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeleteBatchExaBeta? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CancelBatchExaBeta? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.GetUsageGroupByItem>? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetUsageGroupByItem? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.GetUsageProduct>? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetUsageProduct? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.GetCostsGroupByItem>? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetCostsGroupByItem? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.GetCostsProduct>? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetCostsProduct? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetsGetExpandItem>? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsGetExpandItem? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EventsListType>? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventsListType? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.ErrorResponse, global::Exa.X402PaymentChallenge>? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.CreateSearchMonitorResponse, global::Exa.CreateUrlMonitorResponse>? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.ErrorResponse, global::Exa.AgentApiKeyBudgetExceededResponse>? Type660 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.JsonValue?>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ContentsOptionsTextVariant1IncludeSectionsVariant1Item>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ContentsOptionsTextVariant1ExcludeSectionsVariant1Item>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<string, global::System.Collections.Generic.List<string>>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ContentsRequestTextVariant1IncludeSectionsVariant1Item>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ContentsRequestTextVariant1ExcludeSectionsVariant1Item>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorContentsTextIncludeSectionsVariant1Item>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorContentsTextExcludeSectionsVariant1Item>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorWebhookEvent>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UpdateSearchMonitorParametersWebhookEvent>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UpdateUrlMonitorParametersWebhookEvent>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UpdateUrlMonitorInstructionsParametersWebhookEvent>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentDataSource>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.BatchRequestItem>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AnswerStreamTextDeltaChunkChoice>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutput>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchWarningOutput>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchNoticeOutput>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ContentsResponseStatuse>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AnswerResponseCitation>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResult>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultSubpage>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultEntitie>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultExtrasRichImageLink>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultExtrasRichLink>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultExtrasCodeBlock>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ApiErrorDetail>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.OneOf<global::Exa.SearchMonitor, global::Exa.UrlMonitor>>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun>>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorRunOutputGroundingVariant1Item>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorRunOutputGroundingVariant1ItemCitation>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.OneOf<global::Exa.UrlChangeOutputResultVariant1, global::Exa.UrlChangeOutputResultVariant2>>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentDataSourceOutput>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentGrounding>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentCitation>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentRun>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentRunEvent>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Batch>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ApiKey>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UsageRow>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ExpiringBalance>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CostRow>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputSubpage>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputEntitie>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputExtrasRichImageLink>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputExtrasRichLink>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputExtrasCodeBlock>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchCompanyEntityOutputPropertiesWebTrafficHistoryItem>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWork>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcher>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItem>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItem>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWork>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPublicationEntityOutputPropertiesAuthor>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchSynthesisOutputOutputGroundingItem>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchSynthesisOutputOutputGroundingItemCitation>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamTextDeltaChunkOutputChoice>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamTextDeltaChunkOutputChoiceDeltaCitation>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputGroundingItem>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputGroundingItemCitation>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputCitation>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputChoice>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputChoiceDeltaCitation>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamDoneChunkOutputChoice>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamDoneChunkOutputChoiceDeltaCitation>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AnswerStreamCitationsChunkOutputCitation>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorContentsOutputTextIncludeSectionsVariant1Item>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorContentsOutputTextExcludeSectionsVariant1Item>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorWebhookOutputEvent>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateCriterionParameters>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersSearchExcludeItem>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersSearchScopeItem>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersImportItem>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateEnrichmentParameters>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersExcludeItem>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateEnrichmentParametersOption>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetSearchParametersExcludeItem>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetSearchParametersScopeItem>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UpdateEnrichmentParametersOption>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.MonitorBehaviorConfigCriteriaItem>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EventType>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearch>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Import>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetEnrichment>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Monitor>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetExclude>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearchCriteriaItem>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearchExcludeItem>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearchScopeItem>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetEnrichmentOption>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Webset>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItem>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemEvaluation>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EnrichmentResult>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemEvaluationReference>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EnrichmentResultReference>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.PreviewWebsetResponseSearchCriteriaItem>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.PreviewWebsetResponseEnrichment>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.PreviewWebsetResponseEnrichmentOption>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemPreview>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.MonitorRun>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Webhook>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebhookAttempt>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Event>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.GetUsageGroupByItem>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.GetUsageProduct>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.GetCostsGroupByItem>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.GetCostsProduct>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetsGetExpandItem>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EventsListType>? ListType115 { get; set; }
    }
}