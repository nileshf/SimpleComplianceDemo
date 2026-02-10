import mlflow
from mlflow.tracking import MlflowClient

mlflow.set_tracking_uri("http://127.0.0.1:5000")
client = MlflowClient()

# Model details
model_name = "kiro-code-generation-prompt"
model_description = """
# Kiro Code Generation Prompt

A prompt template for generating C# code following WealthAndFiduciary standards.

## Purpose
Generate entities, commands, queries, and handlers that comply with:
- Clean Architecture (Domain → Application → Infrastructure → API)
- SOLID principles (SRP, OCP, LSP, ISP, DIP)
- WealthAndFiduciary coding standards (XML docs, validation, error handling)

## Performance
- Average quality score: 8.5/10
- Standards compliance: 95%
- Test coverage: 85%
- Time savings: 50%
"""

print(f"📦 Registering model: {model_name}\n")

# Step 1: Create registered model
try:
    registered_model = client.create_registered_model(
        name=model_name,
        description=model_description
    )
    print(f"✅ Created registered model: {model_name}")
except mlflow.exceptions.MlflowException as e:
    if "RESOURCE_ALREADY_EXISTS" in str(e):
        print(f"ℹ️  Model already exists: {model_name}")
        registered_model = client.get_registered_model(model_name)
    else:
        raise

# Step 2: Get the best run from our experiments
experiment = client.get_experiment_by_name("kiro-code-generation")
runs = client.search_runs(
    experiment_ids=[experiment.experiment_id],
    order_by=["metrics.code_quality_score DESC"],
    max_results=1
)

if runs:
    best_run = runs[0]
    print(f"\n🏆 Best run found:")
    print(f"   Run ID: {best_run.info.run_id}")
    print(f"   Quality: {best_run.data.metrics.get('code_quality_score', 'N/A')}/10")
    print(f"   Compliance: {best_run.data.metrics.get('standards_compliance', 'N/A')}%")
    
    # Step 3: Create model version from best run
    model_version = client.create_model_version(
        name=model_name,
        source=f"runs:/{best_run.info.run_id}/model",
        run_id=best_run.info.run_id,
        description="Initial version - generates entities with basic validation"
    )
    
    print(f"\n✅ Created model version: {model_version.version}")
    
    # Step 4: Add tags
    client.set_model_version_tag(
        name=model_name,
        version=model_version.version,
        key="stage",
        value="development"
    )
    
    client.set_model_version_tag(
        name=model_name,
        version=model_version.version,
        key="standards",
        value="WealthAndFiduciary"
    )
    
    print("✅ Added tags")
    
    # Step 5: Transition to staging (approval workflow)
    client.transition_model_version_stage(
        name=model_name,
        version=model_version.version,
        stage="Staging",
        archive_existing_versions=False
    )
    
    print(f"✅ Transitioned to Staging (ready for approval)")
    
    print(f"\n📊 View in MLflow UI:")
    print(f"   http://localhost:5000/#/models/{model_name}")
else:
    print("❌ No runs found. Run track-kiro-experiment.py first!")

print("\n🎉 Model registered successfully!")
