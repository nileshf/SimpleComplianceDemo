# MLflow Hands-On Walkthrough

> **Goal**: Learn MLflow experiment tracking and model registry through practical exercises
> 
> **Time**: 30-45 minutes
> 
> **Prerequisites**: 
> - MLflow server running at http://localhost:5000
> - Python 3.13 installed
> - Basic understanding of AI/ML concepts

---

## 🎯 What You'll Learn

1. **Experiment Tracking**: Log parameters, metrics, and artifacts
2. **Model Registry**: Register and version AI "models" (prompts)
3. **Model Cards**: Document models with metadata
4. **Model Governance**: Approval workflow and versioning

---

## 📋 Exercise 1: Track Your First Experiment (10 minutes)

### Scenario: Track Kiro Code Generation

Let's track a Kiro code generation experiment to measure its performance.

### Step 1: Create Python Script

Create a new file: `track-kiro-experiment.py`

```python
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
```

### Step 2: Run the Script

```powershell
cd SimpleComplianceDemo
python track-kiro-experiment.py
```

### Step 3: View in MLflow UI

1. Open http://localhost:5000
2. Click on "kiro-code-generation" experiment
3. Click on the run "Entity-Generation-v1"
4. Explore:
   - **Parameters**: What we asked Kiro to do
   - **Metrics**: How well Kiro performed
   - **Tags**: Metadata for filtering
   - **Artifacts**: Generated code file

### 🎯 What You Learned

- ✅ How to create/get experiments
- ✅ How to start runs and log parameters
- ✅ How to log metrics (performance data)
- ✅ How to log tags (metadata)
- ✅ How to log artifacts (files)

---

## 📋 Exercise 2: Compare Multiple Experiments (10 minutes)

### Scenario: Compare Different Prompt Versions

Let's track multiple runs with different prompt versions to see which performs best.

### Step 1: Create Comparison Script

Create: `compare-prompts.py`

```python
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
```

### Step 2: Run Comparison

```powershell
python compare-prompts.py
```

### Step 3: Compare in MLflow UI

1. Open http://localhost:5000
2. Click "kiro-code-generation" experiment
3. Select all 3 runs (checkboxes)
4. Click "Compare" button
5. View:
   - **Parallel Coordinates Plot**: Visual comparison
   - **Scatter Plot**: Metrics correlation
   - **Contour Plot**: Performance surface
   - **Table**: Side-by-side metrics

### 🎯 What You Learned

- ✅ How to run multiple experiments
- ✅ How to compare runs visually
- ✅ How to identify best performing version
- ✅ How to make data-driven decisions

---

## 📋 Exercise 3: Model Registry (10 minutes)

### Scenario: Register Kiro Prompt as a "Model"

Per AITooling standards, we treat prompts as models and register them.

### Step 1: Create Registry Script

Create: `register-prompt-model.py`

```python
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
```

### Step 2: Register the Model

```powershell
python register-prompt-model.py
```

### Step 3: View in Model Registry

1. Open http://localhost:5000
2. Click "Models" in top navigation
3. Click on "kiro-code-generation-prompt"
4. Explore:
   - **Versions**: All registered versions
   - **Stage**: Current stage (Staging)
   - **Description**: Model documentation
   - **Tags**: Metadata
   - **Source Run**: Link to experiment run

### 🎯 What You Learned

- ✅ How to register models in Model Registry
- ✅ How to create model versions
- ✅ How to add model documentation
- ✅ How to transition stages (Dev → Staging → Production)
- ✅ How to implement approval workflow

---

## 📋 Exercise 4: Model Card (10 minutes)

### Scenario: Create Comprehensive Model Documentation

Per AITooling standards, all models need model cards.

### Step 1: Create Model Card Script

Create: `create-model-card.py`

```python
import mlflow
from mlflow.tracking import MlflowClient

mlflow.set_tracking_uri("http://127.0.0.1:5000")
client = MlflowClient()

model_name = "kiro-code-generation-prompt"

# Comprehensive model card
model_card = """
# Model Card: Kiro Code Generation Prompt v1.0

## Model Details
- **Developer**: WealthAndFiduciary Team
- **Model Date**: January 2025
- **Model Type**: Code Generation Prompt
- **Model Version**: 1.0
- **Framework**: Kiro AI
- **License**: Proprietary

## Intended Use

### Primary Use Cases
- Generate C# entities following WealthAndFiduciary standards
- Create CQRS commands and queries with handlers
- Generate FluentValidation validators
- Create unit and property-based tests
- Enforce Clean Architecture and SOLID principles

### Out-of-Scope Uses
- Production code without human review
- Security-critical code without validation
- Financial calculations without verification
- Code that violates WealthAndFiduciary standards

## Factors

### Relevant Factors
- **Code Complexity**: Simple to moderate complexity
- **Domain Knowledge**: Requires understanding of business domain
- **Standards Compliance**: Must follow WealthAndFiduciary standards

### Evaluation Factors
- **Code Quality**: Readability, maintainability, SOLID compliance
- **Standards Compliance**: Clean Architecture, coding standards
- **Test Coverage**: Minimum 80% for Domain/Application layers
- **Documentation**: XML docs on all public members

## Metrics

### Model Performance Measures
- **Code Quality Score**: 8.5/10 (based on human review)
- **Standards Compliance**: 95% (automated checks)
- **Test Coverage**: 85% average
- **Time Savings**: 50% reduction in development time
- **Lines per Minute**: 75 (vs 30 manual)

### Decision Thresholds
- **Minimum Code Quality**: 7/10
- **Minimum Standards Compliance**: 90%
- **Minimum Test Coverage**: 80%
- **Maximum Duration**: 5 minutes per feature

## Evaluation Data

### Datasets
- **50 code generation tasks** (simple to complex)
- **20 entity creation tasks**
- **15 CQRS command/query tasks**
- **15 test generation tasks**

### Motivation
- Validate prompt performance across use cases
- Ensure standards compliance
- Measure time savings
- Identify improvement areas

## Training Data
N/A (prompt-based model, not trained on data)

## Quantitative Analyses

### Overall Results
- **Code Quality**: 8.5/10 average (range: 7.0-9.5)
- **Standards Compliance**: 95% average (range: 90-98%)
- **Test Coverage**: 85% average (range: 80-92%)
- **Time Savings**: 50% average (range: 40-60%)

### By Task Type
- **Simple Entities**: 9/10 quality, 55% time savings
- **Complex Entities**: 7.5/10 quality, 45% time savings
- **CQRS Commands**: 8.5/10 quality, 50% time savings
- **Test Generation**: 8/10 quality, 45% time savings

## Ethical Considerations

### Bias and Fairness
- **No Bias Concerns**: Code generation is objective
- **No Demographic Factors**: No human characteristics involved
- **No Discriminatory Outcomes**: Code quality is measurable

### Transparency
- **AI Assistance Disclosed**: All AI-generated code is reviewed
- **Human Oversight**: Required for all generated code
- **Audit Trail**: All generations logged in MLflow

### Privacy
- **No PII in Prompts**: Prompts contain no personal data
- **No PII in Generated Code**: Code uses placeholder data
- **Secure Storage**: All artifacts encrypted at rest

## Caveats and Recommendations

### Limitations
- **Requires Human Review**: Always review generated code
- **Not Perfect**: May miss edge cases or complex scenarios
- **Context Dependent**: Performance varies by complexity
- **Standards Knowledge**: Assumes familiarity with WealthAndFiduciary standards

### Recommendations
- **Always Review**: Never deploy AI-generated code without review
- **Validate Security**: Manually validate security-critical code
- **Run Tests**: Always run full test suite before deployment
- **Update Regularly**: Refine prompt based on feedback
- **Track Performance**: Monitor metrics in MLflow

## Model Governance

### Approval Process
1. **Development**: Test prompt in development environment
2. **Staging**: Validate with real scenarios
3. **Review**: Team reviews performance and quality
4. **Approval**: Tech lead approves for production
5. **Production**: Deploy approved version
6. **Monitoring**: Track performance continuously

### Version Control
- **v1.0**: Initial version (current)
- **v1.1**: Planned - improve test generation
- **v2.0**: Planned - add integration test support

### Monitoring
- **Code Quality**: Track in MLflow
- **Standards Compliance**: Automated checks
- **User Feedback**: Collect from developers
- **Performance**: Duration, lines generated

## Contact
- **Team**: WealthAndFiduciary Development Team
- **Email**: team@example.com
- **Slack**: #ai-tooling

## References
- WealthAndFiduciary Architecture: `.kiro/steering/wealth-and-fiduciary-architecture.md`
- WealthAndFiduciary Testing: `.kiro/steering/wealth-and-fiduciary-testing-standards.md`
- WealthAndFiduciary Coding: `.kiro/steering/wealth-and-fiduciary-coding-standards.md`
- AITooling Architecture: `.kiro/steering/Applications/AITooling/app-architecture.md`

---

**Last Updated**: January 2025
**Next Review**: February 2025
"""

print("📝 Creating model card...\n")

# Update model description with full model card
try:
    client.update_registered_model(
        name=model_name,
        description=model_card
    )
    print(f"✅ Model card created for: {model_name}")
    print(f"\n📊 View in MLflow UI:")
    print(f"   http://localhost:5000/#/models/{model_name}")
    print("\n💡 Tip: Click on the model to see the full model card")
except Exception as e:
    print(f"❌ Error: {e}")
    print("   Make sure you ran register-prompt-model.py first!")

print("\n🎉 Model card complete!")
```

### Step 2: Create the Model Card

```powershell
python create-model-card.py
```

### Step 3: View Model Card

1. Open http://localhost:5000
2. Click "Models"
3. Click "kiro-code-generation-prompt"
4. Read the comprehensive model card

### 🎯 What You Learned

- ✅ How to create comprehensive model cards
- ✅ What information to include (per AITooling standards)
- ✅ How to document intended use and limitations
- ✅ How to track ethical considerations
- ✅ How to implement model governance

---

## 🎉 Congratulations!

You've completed the MLflow hands-on walkthrough! You now know how to:

1. ✅ **Track Experiments**: Log parameters, metrics, and artifacts
2. ✅ **Compare Runs**: Identify best performing versions
3. ✅ **Register Models**: Use Model Registry for version control
4. ✅ **Create Model Cards**: Document models comprehensively
5. ✅ **Implement Governance**: Follow AITooling standards

---

## 🚀 Next Steps

### 1. Integrate with Real Workflow

Modify your actual Kiro prompts to log to MLflow:

```
"Generate Transaction entity following WealthAndFiduciary standards.
Track this experiment in MLflow:
- Experiment: kiro-code-generation
- Parameters: feature_type=Entity, entity_name=Transaction
- Metrics: duration, lines_generated, code_quality_score
- Artifacts: generated code file"
```

### 2. Create More Experiments

Create experiments for:
- `kiro-test-generation`
- `kiro-code-review`
- `kiro-bug-analysis`
- `kiro-post-mortem`

### 3. Set Up Approval Workflow

1. Development → Staging → Production
2. Require tech lead approval for Production
3. Track all transitions in MLflow

### 4. Monitor Performance

- Daily: Check experiment metrics
- Weekly: Review model performance
- Monthly: Refine prompts based on data
- Quarterly: Conduct bias audits

---

## 📚 Additional Resources

- **MLflow Documentation**: https://mlflow.org/docs/latest/
- **Model Registry Guide**: https://mlflow.org/docs/latest/model-registry.html
- **Model Cards**: https://mlflow.org/docs/latest/model-registry.html#model-cards
- **AITooling Standards**: `.kiro/steering/Applications/AITooling/app-architecture.md`

---

**Questions?** Ask Kiro! 😊

**Ready to transform your workflow?** Start tracking everything in MLflow! 🚀
