namespace SystemX.SharedKernel.Results;

/// <summary>
/// Categorizes an expected domain or application <see cref="Error"/>.
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// A general expected failure.
    /// </summary>
    Failure = 0,

    /// <summary>
    /// One or more input or business rule validation failures.
    /// </summary>
    Validation = 1,

    /// <summary>
    /// A requested resource could not be found.
    /// </summary>
    NotFound = 2,

    /// <summary>
    /// A state conflict occurred (for example, duplicate key or concurrency mismatch).
    /// </summary>
    Conflict = 3,

    /// <summary>
    /// Authentication is required or has failed.
    /// </summary>
    Unauthorized = 4,

    /// <summary>
    /// The caller lacks permission to perform the operation.
    /// </summary>
    Forbidden = 5,

    /// <summary>
    /// An unexpected failure occurred.
    /// </summary>
    Unexpected = 6,
}
