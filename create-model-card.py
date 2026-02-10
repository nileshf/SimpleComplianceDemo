import mlflow
from datetime import datetime

# Set MLflow tracking URI
mlflow.set_tracking_uri("http://127.0.0.1:5000")

# Get the experiment
experiment_name = "kiro-code-generation"
experiment = mlflow.get_experiment_by_name(experiment_name)

if experiment is None:
    print(f"❌ Experiment '{experiment_name}' not found!")
    print("Please run track-kiro-experiment.py first to create the experiment.")
    exit(1)

experiment_id = experiment.experiment_id
print(f"✅ Found experiment: {experiment_name} (ID: {experiment_id})")

# Get all runs from the experiment
runs = mlflow.search_runs(experiment_ids=[experiment_id])

if runs.empty:
    print("❌ No runs found in this experiment!")
    print("Please run track-kiro-experiment.py or track-transaction-generation.py first.")
    exit(1)

print(f"\n📊 Found {len(runs)} run(s) in experiment")

# Get the best run (highest code_quality_score)
if 'metrics.code_quality_score' in runs.columns:
    best_run = runs.loc[runs['metrics.code_quality_score'].idxmax()]
    print(f"\n🏆 Best run: {best_run['tags.mlflow.runName']} (Quality: {best_run['metrics.code_quality_score']}/10)")
else:
    best_run = runs.iloc[0]
    print(f"\n📝 Using first run: {best_run['tags.mlflow.runName']}")

# Create model card
model_card = f"""# Kiro Code Generation Model Card

## Model Details

**Model Name**: Kiro AI Code Generator  
**Version**: {best_run.get('params.prompt_version', 'v1.0')}  
**Date**: {datetime.now().strftime('%Y-%m-%d')}  
**Owner**: WealthAndFiduciary Development Team  
**Contact**: dev-team@example.com

## Model Description

Kiro is an AI-powered code generation system that produces production-ready code following WealthAndFiduciary standards. The model generates entities, validators, and comprehensive test suites with high standards compliance.

### Intended Use

- **Primary Use**: Generate domain entities, validators, and tests for .NET microservices
- **Target Users**: Software developers, architects, and AI engineers
- **Out-of-Scope**: Production deployment without human review

## Training Data

- **Standards**: WealthAndFiduciary Architecture, Coding, and Testing Standards
- **Frameworks**: .NET 9.0, Entity Framework Core, xUnit, FsCheck, FluentValidation
- **Patterns**: Clean Architecture, SOLID principles, CQRS

## Performance Metrics

### Best Run: {best_run.get('tags.mlflow.runName', 'Unknown')}

| Metric | Value |
|--------|-------|
| **Code Quality Score** | {best_run.get('metrics.code_quality_score', 'N/A')}/10 |
| **Standards Compliance** | {best_run.get('metrics.standards_compliance', 'N/A')}% |
| **Test Coverage** | {best_run.get('metrics.test_coverage', 'N/A')}% |
| **Lines Generated** | {best_run.get('metrics.lines_generated', 'N/A')} |
| **Duration** | {best_run.get('metrics.duration_seconds', 'N/A')}s |
| **Lines per Minute** | {best_run.get('metrics.lines_per_minute', 'N/A')} |

### All Runs Summary

| Run Name | Quality | Compliance | Coverage | Lines |
|----------|---------|------------|----------|-------|
"""

# Add all runs to the table
for idx, run in runs.iterrows():
    run_name = run.get('tags.mlflow.runName', 'Unknown')
    quality = run.get('metrics.code_quality_score', 'N/A')
    compliance = run.get('metrics.standards_compliance', 'N/A')
    coverage = run.get('metrics.test_coverage', 'N/A')
    lines = run.get('metrics.lines_generated', 'N/A')
    model_card += f"| {run_name} | {quality} | {compliance}% | {coverage}% | {lines} |\n"

model_card += f"""
## Ethical Considerations

### Bias and Fairness
- Code generation follows established standards without bias
- All generated code is reviewed by human developers
- No personal data used in training or generation

### Privacy
- No PII or sensitive data in generated code
- All examples use placeholder data
- Complies with data protection regulations

### Safety
- Generated code includes comprehensive validation
- Security best practices enforced
- All code reviewed before production deployment

## Limitations

1. **Human Review Required**: All generated code must be reviewed by developers
2. **Context Dependent**: Quality depends on clear requirements and standards
3. **Standards Specific**: Optimized for WealthAndFiduciary standards
4. **Language Specific**: Currently supports C# and .NET only

## Recommendations

### Best Practices
- ✅ Always review generated code before use
- ✅ Run all generated tests to verify functionality
- ✅ Validate against current standards
- ✅ Use as a starting point, not final solution
- ✅ Track all generations in MLflow for quality monitoring

### When to Use
- ✅ Creating new domain entities
- ✅ Generating boilerplate code
- ✅ Creating test suites
- ✅ Implementing standard patterns

### When NOT to Use
- ❌ Complex business logic without review
- ❌ Security-critical code without audit
- ❌ Production deployment without testing
- ❌ Non-standard architectures

## Model Governance

### Version Control
- All prompts versioned in Git
- Standards tracked in `.kiro/steering/`
- Experiments tracked in MLflow

### Quality Assurance
- Automated metrics tracking
- Human code review required
- Continuous monitoring of quality scores

### Updates and Maintenance
- Standards updated quarterly
- Model prompts refined based on feedback
- Performance metrics reviewed monthly

## References

- **Standards**: `.kiro/steering/wealth-and-fiduciary-*.md`
- **MLflow Experiment**: {experiment_name}
- **Best Run ID**: {best_run.get('run_id', 'N/A')}
- **MLflow UI**: http://localhost:5000/#/experiments/{experiment_id}

## Changelog

### Version {best_run.get('params.prompt_version', 'v1.0')} ({datetime.now().strftime('%Y-%m-%d')})
- Generated comprehensive Transaction entity
- Included FluentValidation validator
- Created 20 unit tests + 10 property-based tests
- Achieved {best_run.get('metrics.code_quality_score', 'N/A')}/10 quality score
- {best_run.get('metrics.standards_compliance', 'N/A')}% standards compliance

---

**Generated**: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}  
**Experiment**: {experiment_name}  
**Total Runs**: {len(runs)}  
**Best Quality**: {runs['metrics.code_quality_score'].max() if 'metrics.code_quality_score' in runs.columns else 'N/A'}/10
"""

# Save model card
output_file = "KIRO-MODEL-CARD.md"
with open(output_file, "w", encoding='utf-8') as f:
    f.write(model_card)

print(f"\n✅ Model card created: {output_file}")
print(f"📄 View the model card to see comprehensive documentation")

# Also log it as an artifact to the best run
with mlflow.start_run(run_id=best_run['run_id']):
    mlflow.log_artifact(output_file, artifact_path="documentation")
    print(f"✅ Model card logged to MLflow run: {best_run.get('tags.mlflow.runName', 'Unknown')}")

print(f"\n🎉 Done! Model card available at: {output_file}")
print(f"🔗 View in MLflow: http://localhost:5000/#/experiments/{experiment_id}/runs/{best_run['run_id']}")
