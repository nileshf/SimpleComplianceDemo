import mlflow
import time
from datetime import datetime

# Set MLflow tracking URI
mlflow.set_tracking_uri("http://127.0.0.1:5000")

# Create or get experiment
experiment_name = "kiro-code-generation"
experiment = mlflow.get_experiment_by_name(experiment_name)

if experiment is None:
    experiment_id = mlflow.create_experiment(experiment_name)
    print(f"✅ Created experiment: {experiment_name}")
else:
    experiment_id = experiment.experiment_id
    print(f"✅ Using existing experiment: {experiment_name}")

# Start a run
with mlflow.start_run(experiment_id=experiment_id, run_name="Entity-Generation-v1") as run:
    print(f"\n🚀 Started run: {run.info.run_id}")
    
    # Log parameters (what we asked Kiro to do)
    mlflow.log_param("feature_type", "Entity")
    mlflow.log_param("entity_name", "Transaction")
    mlflow.log_param("ai_model", "Kiro")
    mlflow.log_param("prompt_version", "v1.0")
    mlflow.log_param("standards", "WealthAndFiduciary")
    
    print("✅ Logged parameters")
    
    # Simulate code generation (in real scenario, this would be actual generation)
    start_time = time.time()
    time.sleep(2)  # Simulate 2 seconds of generation
    end_time = time.time()
    
    duration = end_time - start_time
    lines_generated = 150  # Simulated
    
    # Log metrics (how well Kiro performed)
    mlflow.log_metric("duration_seconds", duration)
    mlflow.log_metric("lines_generated", lines_generated)
    mlflow.log_metric("lines_per_minute", (lines_generated / duration) * 60)
    mlflow.log_metric("code_quality_score", 8.5)  # Out of 10
    mlflow.log_metric("standards_compliance", 95.0)  # Percentage
    mlflow.log_metric("test_coverage", 85.0)  # Percentage
    
    print("✅ Logged metrics")
    
    # Log tags (for filtering and organization)
    mlflow.set_tag("layer", "Domain")
    mlflow.set_tag("architecture", "Clean Architecture")
    mlflow.set_tag("developer", "YourName")
    mlflow.set_tag("date", datetime.now().strftime("%Y-%m-%d"))
    
    print("✅ Logged tags")
    
    # Create a sample artifact (generated code)
    with open("generated_transaction.cs", "w") as f:
        f.write("""using System;
using System.ComponentModel.DataAnnotations;

namespace SimpleComplianceDemo.Domain.Entities
{
    /// <summary>
    /// Represents a financial transaction
    /// </summary>
    public class Transaction : BaseEntity
    {
        /// <summary>
        /// Transaction amount in local currency
        /// </summary>
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }
        
        /// <summary>
        /// Currency code (ISO 4217)
        /// </summary>
        [Required]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Currency must be 3 characters")]
        public string Currency { get; set; } = string.Empty;
        
        /// <summary>
        /// Transaction description
        /// </summary>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
    }
}
""")
    
    # Log the artifact
    mlflow.log_artifact("generated_transaction.cs", artifact_path="generated_code")
    
    print("✅ Logged artifact")
    
    print(f"\n🎉 Experiment complete!")
    print(f"📊 View in MLflow UI: http://localhost:5000/#/experiments/{experiment_id}/runs/{run.info.run_id}")

print("\n✅ Done! Open MLflow UI to see your experiment.")
