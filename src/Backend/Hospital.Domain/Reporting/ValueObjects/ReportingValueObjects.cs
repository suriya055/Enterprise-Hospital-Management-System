namespace Hospital.Domain.Reporting.ValueObjects;

public sealed record KpiMetricValue(
    string MetricName,
    decimal Value,
    string Unit,
    decimal TrendPercentage);

public sealed record ArAgingBucket(
    decimal CurrentAmount,
    decimal Days30Amount,
    decimal Days60Amount,
    decimal Days90PlusAmount,
    decimal TotalOutstanding);

public sealed record KpiSummaryDetail(
    string Category,
    string PeriodName,
    DateTimeOffset GeneratedAt);
