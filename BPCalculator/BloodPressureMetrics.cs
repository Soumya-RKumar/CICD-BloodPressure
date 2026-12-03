
using System.Diagnostics.Metrics;

namespace BPCalculator
{
    public static class BloodPressureMetrics
    {
        public const string MeterName = "BPCalculator.Metrics";

        private static readonly Meter Meter =
            new(MeterName, "1.0.0");

        private static readonly Counter<long> FormSubmissions =
            Meter.CreateCounter<long>(
                "bp.calculator.form.submissions",
                description: "Total BP calculator form submissions.");

        private static readonly Counter<long> ValidationFailures =
            Meter.CreateCounter<long>(
                "bp.calculator.validation.failures",
                description: "Total BP calculator validation failures.");

        public static void RecordFormSubmission()
        {
            FormSubmissions.Add(1);
        }

        public static void RecordValidationFailure()
        {
            ValidationFailures.Add(1);
        }
    }
}