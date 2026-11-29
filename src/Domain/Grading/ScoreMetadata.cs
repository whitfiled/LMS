using System.Text.Json.Nodes;

namespace Domain.Grading;

public class ScoreMetadata
{
    public long Id { get; private set; }
    public long ScoreId { get; set; }
    public JsonObject CalculationDetails { get; set; } = new JsonObject();
    public ScoreMetadataWorkflowState WorkflowState { get; set; } = ScoreMetadataWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Score Score { get; set; } = null!;
}
