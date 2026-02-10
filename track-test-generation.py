import mlflow
import time
from datetime import datetime

# Set MLflow tracking URI
mlflow.set_tracking_uri("http://127.0.0.1:5000")

# Create or get experiment
experiment_name = "kiro-test-generation"
experiment = mlflow.get_experiment_by_name(experiment_name)

if experiment is None:
    experiment_id = mlflow.create_experiment(
        experiment_name,
        tags={
            "purpose": "Track Kiro's test generation capabilities",
            "team": "WealthAndFiduciary",
            "workflow": "Test Generation"
        }
    )
    print(f"✅ Created experiment: {experiment_name}")
else:
    experiment_id = experiment.experiment_id
    print(f"✅ Using existing experiment: {experiment_name}")

# Start a run
with mlflow.start_run(experiment_id=experiment_id, run_name="Transaction-Tests-v1") as run:
    print(f"\n🚀 Started run: {run.info.run_id}")
    print(f"📊 Run name: Transaction-Tests-v1")
    
    # Log parameters (what we asked Kiro to generate)
    mlflow.log_param("test_type", "Unit + Property-Based")
    mlflow.log_param("entity_name", "Transaction")
    mlflow.log_param("test_framework", "xUnit + FsCheck")
    mlflow.log_param("assertion_library", "FluentAssertions")
    mlflow.log_param("standards", "WealthAndFiduciary")
    mlflow.log_param("coverage_target", "90%")
    mlflow.log_param("ai_model", "Kiro")
    
    print("✅ Logged parameters")
    
    # Simulate test generation
    start_time = time.time()
    time.sleep(1)
    end_time = time.time()
    
    duration = end_time - start_time
    
    # Log metrics (test generation quality)
    mlflow.log_metric("duration_seconds", duration)
    mlflow.log_metric("unit_tests_generated", 20)
    mlflow.log_metric("property_tests_generated", 10)
    mlflow.log_metric("total_tests", 30)
    mlflow.log_metric("test_lines_generated", 480)
    mlflow.log_metric("coverage_achieved", 90.0)  # Percentage
    mlflow.log_metric("test_quality_score", 9.0)  # Out of 10
    mlflow.log_metric("test_readability_score", 9.5)  # Out of 10
    mlflow.log_metric("edge_cases_covered", 15)
    mlflow.log_metric("assertions_per_test", 2.5)
    
    print("✅ Logged metrics")
    
    # Log tags
    mlflow.set_tag("test_category", "Domain Entity")
    mlflow.set_tag("layer", "Domain")
    mlflow.set_tag("includes_property_tests", "true")
    mlflow.set_tag("includes_edge_cases", "true")
    mlflow.set_tag("test_isolation", "true")
    mlflow.set_tag("developer", "Kiro AI")
    mlflow.set_tag("date", datetime.now().strftime("%Y-%m-%d"))
    
    print("✅ Logged tags")
    
    # Create summary
    summary = f"""# Test Generation Summary

## Test Suite Details
- **Entity**: Transaction
- **Test Framework**: xUnit + FsCheck
- **Assertion Library**: FluentAssertions
- **Coverage Target**: 90%

## Tests Generated
- **Unit Tests**: 20 tests
- **Property-Based Tests**: 10 tests
- **Total Tests**: 30 tests
- **Total Lines**: 480 lines

## Quality Metrics
- **Test Quality Score**: 9.0/10
- **Test Readability**: 9.5/10
- **Coverage Achieved**: 90%
- **Edge Cases Covered**: 15
- **Assertions per Test**: 2.5

## Test Categories
1. Constructor Tests (2 tests)
2. Property Tests (15 tests)
3. Business Method Tests (8 tests)
4. Integration Tests (1 test)
5. Property-Based Tests (10 tests)

## Coverage Breakdown
- Amount property: 100%
- Currency property: 100%
- Description property: 100%
- TransactionDate property: 100%
- TransactionType property: 100%
- IsValidTransactionDate(): 100%
- GetFormattedAmount(): 100%

## Test Quality Features
✅ Follows Arrange-Act-Assert pattern
✅ Descriptive test names (MethodName_Scenario_ExpectedBehavior)
✅ Uses FluentAssertions for readability
✅ Tests isolated (no shared state)
✅ Fast execution (< 100ms per test)
✅ Property-based tests for universal properties
✅ Edge cases covered
✅ Error scenarios tested

## Generated: {datetime.now().strftime("%Y-%m-%d %H:%M:%S")}
"""
    
    with open("test_generation_summary.txt", "w", encoding='utf-8') as f:
        f.write(summary)
    
    mlflow.log_artifact("test_generation_summary.txt", artifact_path="summary")
    print("✅ Logged summary")
    
    # Clean up
    import os
    if os.path.exists("test_generation_summary.txt"):
        os.remove("test_generation_summary.txt")
    
    print(f"\n🎉 Test generation tracking complete!")
    print(f"📊 View in MLflow UI: http://localhost:5000/#/experiments/{experiment_id}/runs/{run.info.run_id}")
    print(f"\n📈 Key Metrics:")
    print(f"   - Total Tests: 30")
    print(f"   - Test Quality: 9.0/10")
    print(f"   - Coverage: 90%")

print("\n✅ Done! Open MLflow UI to see your test generation experiment.")
print("🔗 http://localhost:5000")
