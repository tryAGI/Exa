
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
        public global::Exa.BatchMonitorsRequest? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequestAction? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequestFilter? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsRequestFilterStatus? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParameters? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersStatus? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersSearch? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersTrigger? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersWebhook? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateSearchMonitorParametersWebhookEvent>? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateSearchMonitorParametersWebhookEvent? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateAgentRunRequest? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentEffort? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateAgentRunRequestInput? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>>? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentDataSource>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentDataSource? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentBudget? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateBatchRequest? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.BatchRequestItem>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchRequestItem? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchRequestItemUrl? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamTextDeltaChunk? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AnswerStreamTextDeltaChunkChoice>? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamTextDeltaChunkChoice? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamTextDeltaChunkChoiceDelta? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResponse? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisResponse? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultsResponse? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutput>? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutput? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostDollarsOutput? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchDecisionsOutput? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchWarningOutput>? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchWarningOutput? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchNoticeOutput>? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchNoticeOutput? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutput? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ErrorResponse? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.X402PaymentChallenge? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.X402PaymentChallengeResource? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponse? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.ContentsResponseStatuse>? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuse? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuseStatus? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuseSource? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ContentsResponseStatuseError? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerResponse? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<string, global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AnswerResponseCitation>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerResponseCitation? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResponse? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResult>? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResult? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultSubpage>? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultSubpage? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultEntitie>? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultEntitie? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutput? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutput? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutput? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultEntitieDiscriminator? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultEntitieDiscriminatorType? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtras? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultExtrasRichImageLink>? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtrasRichImageLink? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultExtrasRichLink>? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtrasRichLink? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.FindSimilarResultExtrasCodeBlock>? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.FindSimilarResultExtrasCodeBlock? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateSearchMonitorResponse? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateSearchMonitorResponseStatus? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorSearchOutput? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorTriggerOutput? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaOutputVariant1? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorWebhookOutput? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListSearchMonitorsResponse? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitor>? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitor? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorStatus? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsResponse? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchMonitorsResponseAction? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.TriggerSearchMonitorResponse? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListSearchMonitorRunsResponse? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorRun>? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRun? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunStatus? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutput? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunFailReason? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorRunOutputGroundingVariant1Item>? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutputGroundingVariant1Item? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorRunOutputGroundingVariant1ItemCitation>? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutputGroundingVariant1ItemCitation? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunOutputGroundingVariant1ItemConfidence? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRun? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunStatus? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentStopReason? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunRequest? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentError? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunOutput? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentUsage? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentCostDollars? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunRequestInput? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentDataSourceOutput>? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentDataSourceOutput? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentBudgetOutput? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentErrorType? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentErrorCode? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentGrounding>? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentGrounding? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentCitation>? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentCitation? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentGroundingConfidence? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, int>? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunEvent? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunEventEvent? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentErrorResponse? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentApiKeyBudgetExceededResponse? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunList? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentRun>? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeleteAgentRunResponse? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AgentRunEventList? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AgentRunEvent>? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Batch? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchStatus? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchRequestCounts? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.BatchList? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Batch>? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeletedBatch? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsTeamInfo? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsTeamInfoConcurrency? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsTeamInfoLimits? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEvent? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunEventData? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventDiscriminator? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorWebhookEventDiscriminatorType? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunEventDataStatus? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorRunEventDataFailReason? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamChunk? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamCitationsChunkOutput? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamCostChunkOutput? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamErrorChunkOutput? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamChunk? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutput? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutput? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamResultsChunkOutput? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamResetChunkOutput? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutput? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamErrorChunkOutput? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamChunkDiscriminator? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamChunkDiscriminatorType? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputSubpage>? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputSubpage? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputEntitie>? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputEntitie? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputEntitieDiscriminator? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputEntitieDiscriminatorType? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtras? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputExtrasRichImageLink>? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtrasRichImageLink? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputExtrasRichLink>? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtrasRichLink? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchResultOutputExtrasCodeBlock>? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchResultOutputExtrasCodeBlock? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputProperties? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesWorkforce? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesHeadquarters? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesFinancials? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesFinancialsFundingLatestRound? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesWebTraffic? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchCompanyEntityOutputPropertiesWebTrafficHistoryItem>? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesWebTrafficHistoryItem? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearch? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWork>? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWork? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWorkType? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcher>? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcher? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcherPerson? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputProperties? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItem>? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItem? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItemDates? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItemCompany? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItem>? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItem? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItemDates? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItemInstitution? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesResearch? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWork>? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWork? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWorkType? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutputProperties? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutputPropertiesType? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchPublicationEntityOutputPropertiesAuthor>? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchPublicationEntityOutputPropertiesAuthor? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostDollarsOutputSearch? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CostDollarsOutputContents? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionAnswerOutput>? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutput? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionNoulAnswerOutput? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionChoiceAnswerOutput? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionScoreAnswerOutput? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionRefusalOutput? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutputDiscriminator? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DecisionAnswerOutputDiscriminatorType? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchSynthesisOutputOutputGroundingItem>? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutputGroundingItem? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchSynthesisOutputOutputGroundingItemCitation>? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutputGroundingItemCitation? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchSynthesisOutputOutputGroundingItemConfidence? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamTextDeltaChunkOutputChoice>? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutputChoice? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutputChoiceDelta? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamTextDeltaChunkOutputChoiceDeltaCitation>? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamTextDeltaChunkOutputChoiceDeltaCitation? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputGroundingItem>? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputGroundingItem? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputGroundingItemCitation>? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputGroundingItemCitation? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputGroundingItemConfidence? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputCitation>? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputCitation? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputChoice>? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputChoice? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputChoiceDelta? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamGroundingChunkOutputChoiceDeltaCitation>? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamGroundingChunkOutputChoiceDeltaCitation? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamDoneChunkOutputChoice>? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutputChoice? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutputChoiceDelta? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchStreamDoneChunkOutputChoiceDeltaCitation>? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamDoneChunkOutputChoiceDeltaCitation? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchStreamErrorChunkOutputError? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.AnswerStreamCitationsChunkOutputCitation>? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamCitationsChunkOutputCitation? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamErrorChunkOutputPayload? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.AnswerStreamErrorChunkOutputPayloadError? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutput? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsOutputText>? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputText? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputTextVerbosity? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorContentsOutputTextIncludeSectionsVariant1Item>? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputTextIncludeSectionsVariant1Item? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorContentsOutputTextExcludeSectionsVariant1Item>? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputTextExcludeSectionsVariant1Item? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsOutputHighlights>? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputHighlights? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputHighlightsVerbosity? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SummaryWithMaxTokensOptionsOutput>? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SummaryWithMaxTokensOptionsOutput? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputExtras? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<bool?, global::Exa.SearchMonitorContentsOutputContext>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputContext? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.SearchMonitorContentsOutputLivecrawl?, string>? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorContentsOutputLivecrawl? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OutputSchemaTextOutput? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaOutputVariant1Discriminator? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorOutputSchemaOutputVariant1DiscriminatorType? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorWebhookOutputEvent>? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.SearchMonitorWebhookOutputEvent? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParameters? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearch? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Entity? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateCriterionParameters>? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateCriterionParameters? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersSearchExcludeItem>? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchExcludeItem? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchExcludeItemSource? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersSearchScopeItem>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchScopeItem? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchScopeItemSource? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersSearchScopeItemRelationship? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersImportItem>? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersImportItem? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersImportItemSource? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateEnrichmentParameters>? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateEnrichmentParameters? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetParametersExcludeItem>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersExcludeItem? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetParametersExcludeItemSource? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CompanyEntity? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PersonEntity? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ArticleEntity? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ResearchPaperEntity? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CustomEntity? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichmentFormat? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateEnrichmentParametersOption>? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateEnrichmentParametersOption? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateWebsetRequest? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParameters? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetSearchParametersExcludeItem>? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersExcludeItem? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersExcludeItemSource? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.CreateWebsetSearchParametersScopeItem>? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersScopeItem? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersScopeItemSource? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebsetSearchParametersScopeItemRelationship? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchBehavior? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateEnrichmentParameters? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.UpdateEnrichmentParametersOption>? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateEnrichmentParametersOption? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetParameters? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetParametersSearch? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateMonitorParameters? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorCadence? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorBehavior? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorBehaviorConfig? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.MonitorBehaviorConfigCriteriaItem>? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorBehaviorConfigCriteriaItem? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateMonitor? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateMonitorStatus? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParameters? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1Format? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersVariant1Csv? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersDiscriminator? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportParametersDiscriminatorFormat? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateImport? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateWebhookParameters? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EventType>? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventType? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.UpdateWebhookParameters? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Webset? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetStatus? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearch>? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearch? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Import>? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Import? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetEnrichment>? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichment? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Monitor>? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Monitor? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetExclude>? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetExclude? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetExcludeSource? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchStatus? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearchCriteriaItem>? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCriteriaItem? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearchExcludeItem>? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchExcludeItem? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchExcludeItemSource? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetSearchScopeItem>? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchScopeItem? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchScopeItemSource? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchScopeItemRelationship? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchProgress? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecall? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecallExpected? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecallExpectedConfidence? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchRecallExpectedBounds? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCostDollars? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetSearchCanceledReason? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportObject? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportStatus? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportFormat? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ImportFailedReason? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichmentStatus? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetEnrichmentOption>? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetEnrichmentOption? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorObject? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorStatus? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRun? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunObject? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunStatus? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.MonitorRunType? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebsetsResponse? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Webset>? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetWebsetResponse? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetWebsetResponseVariant2? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItem>? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItem? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemSource? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonProperties? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyProperties? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemArticleProperties? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemResearchPaperProperties? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCustomProperties? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemEvaluation>? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEvaluation? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EnrichmentResult>? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EnrichmentResult? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPerson? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonCompany? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem>? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItemDates? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItemCompany? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem>? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItemDates? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItemInstitution? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompany? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyHeadquarters? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyFinancials? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyFinancialsFundingLatestRound? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCompanyPropertiesCompanyWebTraffic? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemArticlePropertiesArticle? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemResearchPaperPropertiesResearchPaper? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemCustomPropertiesCustom? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEvaluationSatisfied? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemEvaluationReference>? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemEvaluationReference? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EnrichmentResultStatus? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EnrichmentResultReference>? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EnrichmentResultReference? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebsetItemResponse? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponse? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseSearch? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.CompanyEntity, global::Exa.PersonEntity, global::Exa.ArticleEntity, global::Exa.ResearchPaperEntity, global::Exa.CustomEntity>? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.PreviewWebsetResponseSearchCriteriaItem>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseSearchCriteriaItem? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.PreviewWebsetResponseEnrichment>? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseEnrichment? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseEnrichmentFormat? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.PreviewWebsetResponseEnrichmentOption>? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.PreviewWebsetResponseEnrichmentOption? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetItemPreview>? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetItemPreview? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListMonitorsResponse? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListMonitorRunsResponse? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.MonitorRun>? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponse? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseObject? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseStatus? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseFormat? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateImportResponseFailedReason? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListImportsResponse? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Webhook? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebhookStatus? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebhooksResponse? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Webhook>? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListWebhookAttemptsResponse? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebhookAttempt>? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebhookAttempt? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListEventsResponse? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.Event>? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.Event? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetCreatedEvent? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetDeletedEvent? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetIdleEvent? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetPausedEvent? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetItemCreatedEvent? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetItemEnrichedEvent? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetSearchCreatedEvent? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetSearchUpdatedEvent? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetSearchCanceledEvent? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventWebsetSearchCompletedEvent? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventImportCreatedEvent? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventImportCompletedEvent? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventMonitorCreatedEvent? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventMonitorUpdatedEvent? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventMonitorDeletedEvent? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventMonitorRunCreatedEvent? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventMonitorRunCompletedEvent? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventDiscriminator? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventDiscriminatorType? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListMonitorsStatus? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateAgentRunAccept? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListAgentRunEventsAccept? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CreateBatchExaBeta? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.ListBatchesExaBeta? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.GetBatchExaBeta? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.DeleteBatchExaBeta? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.CancelBatchExaBeta? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.WebsetsGetExpandItem>? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.WebsetsGetExpandItem? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Exa.EventsListType>? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.EventsListType? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.ErrorResponse, global::Exa.X402PaymentChallenge>? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Exa.OneOf<global::Exa.ErrorResponse, global::Exa.AgentApiKeyBudgetExceededResponse>? Type580 { get; set; }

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
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentDataSource>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.BatchRequestItem>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AnswerStreamTextDeltaChunkChoice>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutput>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchWarningOutput>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchNoticeOutput>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.ContentsResponseStatuse>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AnswerResponseCitation>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResult>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultSubpage>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultEntitie>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultExtrasRichImageLink>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultExtrasRichLink>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.FindSimilarResultExtrasCodeBlock>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitor>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorRun>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorRunOutputGroundingVariant1Item>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorRunOutputGroundingVariant1ItemCitation>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentDataSourceOutput>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentGrounding>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentCitation>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentRun>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AgentRunEvent>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Batch>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputSubpage>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputEntitie>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputExtrasRichImageLink>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputExtrasRichLink>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchResultOutputExtrasCodeBlock>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchCompanyEntityOutputPropertiesWebTrafficHistoryItem>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchCompanyEntityOutputPropertiesResearchNotableWork>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchCompanyEntityOutputPropertiesResearchTopResearcher>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPersonEntityOutputPropertiesWorkHistoryItem>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPersonEntityOutputPropertiesEducationHistoryItem>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPersonEntityOutputPropertiesResearchNotableWork>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchPublicationEntityOutputPropertiesAuthor>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchSynthesisOutputOutputGroundingItem>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchSynthesisOutputOutputGroundingItemCitation>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamTextDeltaChunkOutputChoice>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamTextDeltaChunkOutputChoiceDeltaCitation>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputGroundingItem>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputGroundingItemCitation>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputCitation>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputChoice>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamGroundingChunkOutputChoiceDeltaCitation>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamDoneChunkOutputChoice>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchStreamDoneChunkOutputChoiceDeltaCitation>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.AnswerStreamCitationsChunkOutputCitation>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorContentsOutputTextIncludeSectionsVariant1Item>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorContentsOutputTextExcludeSectionsVariant1Item>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.SearchMonitorWebhookOutputEvent>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateCriterionParameters>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersSearchExcludeItem>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersSearchScopeItem>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersImportItem>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateEnrichmentParameters>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetParametersExcludeItem>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateEnrichmentParametersOption>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetSearchParametersExcludeItem>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.CreateWebsetSearchParametersScopeItem>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.UpdateEnrichmentParametersOption>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.MonitorBehaviorConfigCriteriaItem>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EventType>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearch>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Import>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetEnrichment>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Monitor>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetExclude>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearchCriteriaItem>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearchExcludeItem>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetSearchScopeItem>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetEnrichmentOption>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Webset>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItem>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemEvaluation>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EnrichmentResult>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemPersonPropertiesPersonWorkHistoryItem>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemPersonPropertiesPersonEducationHistoryItem>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemEvaluationReference>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EnrichmentResultReference>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.PreviewWebsetResponseSearchCriteriaItem>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.PreviewWebsetResponseEnrichment>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.PreviewWebsetResponseEnrichmentOption>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetItemPreview>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.MonitorRun>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Webhook>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebhookAttempt>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.Event>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.WebsetsGetExpandItem>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Exa.EventsListType>? ListType102 { get; set; }
    }
}