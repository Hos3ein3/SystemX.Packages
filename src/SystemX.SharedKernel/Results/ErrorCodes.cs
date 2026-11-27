namespace SystemX.SharedKernel.Results;

/// <summary>
/// Well-known error code constants following the <c>Area.Reason</c> convention.
/// </summary>
public static class ErrorCodes
{
    /// <summary>
    /// Common error codes shared across services.
    /// </summary>
    public static class Common
    {
        /// <summary>
        /// Error code for a missing resource.
        /// </summary>
        public const string NotFound = "Common.NotFound";

        /// <summary>
        /// Error code for a state or concurrency conflict.
        /// </summary>
        public const string Conflict = "Common.Conflict";

        /// <summary>
        /// Error code for an unauthenticated caller.
        /// </summary>
        public const string Unauthorized = "Common.Unauthorized";

        /// <summary>
        /// Error code for an unauthorized (forbidden) action.
        /// </summary>
        public const string Forbidden = "Common.Forbidden";

        /// <summary>
        /// Error code for a validation failure.
        /// </summary>
        public const string Validation = "Common.Validation";

        /// <summary>
        /// Error code for an unexpected error.
        /// </summary>
        public const string Unexpected = "Common.Unexpected";

        /// <summary>
        /// Error code for a general failure.
        /// </summary>
        public const string Failure = "Common.Failure";
    }
}
