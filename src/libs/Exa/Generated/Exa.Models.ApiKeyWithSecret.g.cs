
#nullable enable

namespace Exa
{
    /// <summary>
    /// An API key with its full secret, returned when the secret is issued.
    /// </summary>
    public sealed partial class ApiKeyWithSecret
    {
        /// <summary>
        /// API key ID. Stays the same across rotations. Treat it as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The object type, always `api_key`.
        /// </summary>
        /// <default>"api_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "api_key";

        /// <summary>
        /// The current secret with all but its start and end masked, for recognizing the key. `null` for keys whose secret has no redacted form.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redactedSecret")]
        public string? RedactedSecret { get; set; }

        /// <summary>
        /// Display name. Not unique.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Whether the key works. `false` when the key is disabled or expired, and then the key can't be changed. Computed when the key is returned. A request cannot set it. Requests with a working key are still refused while the key or its team is over budget or out of credits.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool Enabled { get; set; } = default!;

        /// <summary>
        /// Requests per second. `null` means the key follows the team's rate limit, including later changes to it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rateLimit")]
        public int? RateLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budgetDollars")]
        public double? BudgetDollars { get; set; }

        /// <summary>
        /// Whether the key has spent its budget for the current billing period. While it is `true`, requests with the key are refused with `402 API_KEY_BUDGET_EXCEEDED`. It turns `false` when a new billing period starts or the budget is raised or removed. It can trail the key's spend by up to an hour. `false` for a key with no budget. A request cannot set it.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("overBudget")]
        public bool OverBudget { get; set; } = default!;

        /// <summary>
        /// The secret replaced by an earlier rotation, while it still works. `null` when no previous secret works.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previousSecret")]
        public global::Exa.ApiKeyPreviousSecret? PreviousSecret { get; set; }

        /// <summary>
        /// When the key was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// The full secret, returned only in the first response that issues it, so store it securely now. Absent when the response replays an earlier request with the same `Idempotency-Key`. To get a new secret, rotate the key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret")]
        public string? Secret { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyWithSecret" /> class.
        /// </summary>
        /// <param name="id">
        /// API key ID. Stays the same across rotations. Treat it as opaque.
        /// </param>
        /// <param name="name">
        /// Display name. Not unique.
        /// </param>
        /// <param name="createdAt">
        /// When the key was created.
        /// </param>
        /// <param name="redactedSecret">
        /// The current secret with all but its start and end masked, for recognizing the key. `null` for keys whose secret has no redacted form.
        /// </param>
        /// <param name="rateLimit">
        /// Requests per second. `null` means the key follows the team's rate limit, including later changes to it.
        /// </param>
        /// <param name="budgetDollars"></param>
        /// <param name="previousSecret">
        /// The secret replaced by an earlier rotation, while it still works. `null` when no previous secret works.
        /// </param>
        /// <param name="secret">
        /// The full secret, returned only in the first response that issues it, so store it securely now. Absent when the response replays an earlier request with the same `Idempotency-Key`. To get a new secret, rotate the key.
        /// </param>
        /// <param name="object">
        /// The object type, always `api_key`.
        /// </param>
        /// <param name="enabled">
        /// Whether the key works. `false` when the key is disabled or expired, and then the key can't be changed. Computed when the key is returned. A request cannot set it. Requests with a working key are still refused while the key or its team is over budget or out of credits.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="overBudget">
        /// Whether the key has spent its budget for the current billing period. While it is `true`, requests with the key are refused with `402 API_KEY_BUDGET_EXCEEDED`. It turns `false` when a new billing period starts or the budget is raised or removed. It can trail the key's spend by up to an hour. `false` for a key with no budget. A request cannot set it.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyWithSecret(
            string id,
            string name,
            global::System.DateTime createdAt,
            string? redactedSecret,
            int? rateLimit,
            double? budgetDollars,
            global::Exa.ApiKeyPreviousSecret? previousSecret,
            string? secret,
            string @object = "api_key",
            bool enabled = default!,
            bool overBudget = default!)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.RedactedSecret = redactedSecret;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Enabled = enabled;
            this.RateLimit = rateLimit;
            this.BudgetDollars = budgetDollars;
            this.OverBudget = overBudget;
            this.PreviousSecret = previousSecret;
            this.CreatedAt = createdAt;
            this.Secret = secret;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyWithSecret" /> class.
        /// </summary>
        public ApiKeyWithSecret()
        {
        }

    }
}