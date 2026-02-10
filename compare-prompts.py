import mlflow
import time
import random

mlflow.set_tracking_uri("http://127.0.0.1:5000")
experiment_name = "kiro-code-generation"

# Simulate 3 different prompt versions
prompt_versions = [
    {"version": "v1.0", "description": "Basic prompt"},
    {"version": "v1.1", "description": "Added XML docs requirement"},
    {"version": "v2.0", "description": "Added PBT + Clean Architecture"}
]

print("🚀 Running 3 experiments with different prompt versions...\n")

for prompt in prompt_versions:
    with mlflow.start_run(experiment_id=mlflow.get_experiment_by_name(experiment_name).experiment_id,
                          run_name=f"Entity-Generation-{prompt['version']}") as run:
        
        print(f"📝 Testing prompt {prompt['version']}: {prompt['description']}")
        
        # Log parameters
        mlflow.log_param("prompt_version", prompt["version"])
        mlflow.log_param("prompt_description", prompt["description"])
        mlflow.log_param("feature_type", "Entity")
        
        # Simulate different performance based on version
        if prompt["version"] == "v1.0":
            # Basic prompt - faster but lower quality
            duration = random.uniform(1.5, 2.0)
            lines = random.randint(100, 120)
            quality = random.uniform(7.0, 7.5)
            compliance = random.uniform(80, 85)
            coverage = random.uniform(70, 75)
        elif prompt["version"] == "v1.1":
            # Added docs - slightly slower, better quality
            duration = random.uniform(2.0, 2.5)
            lines = random.randint(130, 150)
            quality = random.uniform(8.0, 8.5)
            compliance = random.uniform(90, 93)
            coverage = random.uniform(80, 83)
        else:  # v2.0
            # Full standards - slowest but best quality
            duration = random.uniform(2.5, 3.0)
            lines = random.randint(150, 180)
            quality = random.uniform(8.5, 9.0)
            compliance = random.uniform(95, 98)
            coverage = random.uniform(85, 90)
        
        time.sleep(duration)
        
        # Log metrics
        mlflow.log_metric("duration_seconds", duration)
        mlflow.log_metric("lines_generated", lines)
        mlflow.log_metric("lines_per_minute", (lines / duration) * 60)
        mlflow.log_metric("code_quality_score", quality)
        mlflow.log_metric("standards_compliance", compliance)
        mlflow.log_metric("test_coverage", coverage)
        
        print(f"  ⏱️  Duration: {duration:.2f}s")
        print(f"  📏 Lines: {lines}")
        print(f"  ⭐ Quality: {quality:.1f}/10")
        print(f"  ✅ Compliance: {compliance:.1f}%")
        print(f"  🧪 Coverage: {coverage:.1f}%\n")

print("✅ Done! Compare runs in MLflow UI:")
print("   http://localhost:5000/#/experiments/1")
print("\n💡 Tip: Click 'Compare' button to see side-by-side comparison")
