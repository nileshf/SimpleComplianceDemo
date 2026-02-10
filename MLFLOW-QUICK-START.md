# MLflow Quick Start Guide

> **Goal**: Get started with MLflow in 5 minutes
> 
> **Status**: ✅ MLflow server is running at http://localhost:5000

---

## ✅ What You've Already Done

1. ✅ Installed MLflow (`pip install mlflow`)
2. ✅ Started MLflow server (`mlflow server --host 127.0.0.1 --port 5000`)
3. ✅ Ran your first experiment (`track-kiro-experiment.py`)
4. ✅ Created experiment "kiro-code-generation"
5. ✅ Logged parameters, metrics, tags, and artifacts

---

## 🎯 Next Steps (Choose Your Path)

### Path A: Quick Exploration (5 minutes)

**Just want to see what MLflow can do?**

1. **Open MLflow UI**: http://localhost:5000
2. **Click on "kiro-code-generation" experiment**
3. **Click on "Entity-Generation-v1" run**
4. **Explore the tabs**:
   - Parameters: What we asked Kiro to do
   - Metrics: How well Kiro performed
   - Tags: Metadata for filtering
   - Artifacts: Generated code file

**That's it! You've seen MLflow in action.** 🎉

---

### Path B: Complete Walkthrough (30 minutes)

**Want to learn everything?**

Follow the **MLFLOW-HANDS-ON-WALKTHROUGH.md** guide:

1. **Exercise 1**: Track experiments ✅ (You just did this!)
2. **Exercise 2**: Compare multiple experiments (10 min)
3. **Exercise 3**: Model Registry (10 min)
4. **Exercise 4**: Model Cards (10 min)

**Commands:**

```powershell
# Exercise 2: Compare prompt versions
python compare-prompts.py

# Exercise 3: Register model
python register-prompt-model.py

# Exercise 4: Create model card
python create-model-card.py
```

---

### Path C: Real-World Integration (15 minutes)

**Want to integrate MLflow with your actual workflow?**

1. **Read the AI Integration Guide**: `AI-INTEGRATION-GUIDE.md`
2. **Read the Quick Reference**: `AI-INTEGRATION-QUICK-REFERENCE.md`
3. **Start using Kiro with MLflow tracking**:

```
"Generate Transaction entity following WealthAndFiduciary standards.
Track this in MLflow experiment 'kiro-code-generation':
- Parameters: feature_type=Entity, entity_name=Transaction
- Metrics: duration, lines_generated, code_quality_score
- Artifacts: generated code file"
```

---

## 📊 What You Can Do with MLflow

### 1. Track Experiments
- Log what you're testing (parameters)
- Log how well it works (metrics)
- Log generated files (artifacts)
- Compare different approaches

### 2. Model Registry
- Register AI "models" (prompts)
- Version control (v1.0, v1.1, v2.0)
- Approval workflow (Dev → Staging → Production)
- Track which version is in production

### 3. Model Cards
- Document models comprehensively
- Explain intended use and limitations
- Track performance metrics
- Ensure ethical considerations

### 4. Model Governance (AITooling Standard)
- Centralized registry for all models
- Approval process before production
- Bias detection and fairness audits
- Reproducible experiments

---

## 🎓 Key Concepts

### Experiment
A collection of related runs (e.g., "kiro-code-generation")

### Run
A single execution with specific parameters (e.g., "Entity-Generation-v1")

### Parameters
What you're testing (e.g., prompt_version="v1.0")

### Metrics
How well it works (e.g., code_quality_score=8.5)

### Artifacts
Files generated (e.g., generated code)

### Model Registry
Version control for AI models/prompts

### Model Card
Comprehensive documentation for a model

---

## 💡 Pro Tips

### 1. Always Track Experiments
```python
with mlflow.start_run(run_name="My-Feature"):
    mlflow.log_param("feature", "Transaction")
    mlflow.log_metric("quality", 8.5)
```

### 2. Compare Before Deciding
- Run multiple experiments with different approaches
- Use MLflow UI to compare side-by-side
- Choose the best performing version

### 3. Version Control Prompts
- Register prompts in Model Registry
- Track which version is in production
- Easy rollback if needed

### 4. Document Everything
- Create model cards for all models
- Explain intended use and limitations
- Track ethical considerations

---

## 🚀 Common Commands

### Start MLflow Server
```powershell
mlflow server --host 127.0.0.1 --port 5000
```

### View MLflow UI
```
http://localhost:5000
```

### Run Experiments
```powershell
# Track single experiment
python track-kiro-experiment.py

# Compare multiple versions
python compare-prompts.py

# Register model
python register-prompt-model.py
```

### Stop MLflow Server
Close the PowerShell window running MLflow

---

## 📚 Resources

### Documentation
- **MLflow Hands-On Walkthrough**: `MLFLOW-HANDS-ON-WALKTHROUGH.md` (detailed exercises)
- **AI Integration Guide**: `AI-INTEGRATION-GUIDE.md` (comprehensive guide)
- **AI Quick Reference**: `AI-INTEGRATION-QUICK-REFERENCE.md` (print this!)
- **MLflow Official Docs**: https://mlflow.org/docs/latest/

### Steering Files (MUST READ)
- **AITooling Architecture**: `.kiro/steering/Applications/AITooling/app-architecture.md`
  - MLflow requirements (MANDATORY)
  - Model governance standards
  - Experiment tracking guidelines

---

## 🆘 Troubleshooting

### MLflow UI Not Loading?
```powershell
# Check if server is running
# Look for PowerShell window with MLflow output

# If not running, start it:
mlflow server --host 127.0.0.1 --port 5000
```

### Python Script Errors?
```powershell
# Make sure you're in the right directory
cd SimpleComplianceDemo

# Make sure MLflow is installed
pip install mlflow

# Make sure server is running
# Open http://localhost:5000 in browser
```

### Can't Find Experiment?
```powershell
# Run the first script to create it
python track-kiro-experiment.py
```

---

## 🎉 You're Ready!

You now have:
- ✅ MLflow server running
- ✅ First experiment tracked
- ✅ Understanding of key concepts
- ✅ Scripts ready to run
- ✅ Documentation to reference

**Choose your path above and start exploring!** 🚀

---

## 📞 Need Help?

- **Ask Kiro**: "How do I track experiments in MLflow?"
- **Read the Walkthrough**: `MLFLOW-HANDS-ON-WALKTHROUGH.md`
- **Check the Guide**: `AI-INTEGRATION-GUIDE.md`
- **Official Docs**: https://mlflow.org/docs/latest/

**Happy tracking!** 📊✨
