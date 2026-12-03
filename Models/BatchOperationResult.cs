namespace CollegeCourseRegistration.Models
{
    /// <summary>
    /// Holds the array-backed outcome of a batch registration or cancellation operation.
    /// </summary>
    public class BatchOperationResult
    {
        public string[] SucceededCodes { get; }
        public string[] SkippedDetails { get; }
        public string SummaryMessage { get; }

        public int SucceededCount => SucceededCodes.Length;
        public int SkippedCount => SkippedDetails.Length;

        public BatchOperationResult(string[] succeededCodes, string[] skippedDetails, string summaryMessage)
        {
            SucceededCodes = succeededCodes;
            SkippedDetails = skippedDetails;
            SummaryMessage = summaryMessage;
        }
    }
}
