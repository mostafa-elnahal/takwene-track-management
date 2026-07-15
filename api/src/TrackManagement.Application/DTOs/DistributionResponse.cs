namespace TrackManagement.Application.DTOs;

public class DistributionResponse
{
    public string DspName { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
