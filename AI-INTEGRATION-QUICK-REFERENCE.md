# AI Integration Quick Reference Card

> **Print this and keep it handy!**

## 🎯 Always Reference These Steering Files

```
"Follow WealthAndFiduciary standards:
- .kiro/steering/wealth-and-fiduciary-architecture.md (Clean Architecture, SOLID)
- .kiro/steering/wealth-and-fiduciary-testing-standards.md (Testing pyramid, 80% coverage)
- .kiro/steering/wealth-and-fiduciary-coding-standards.md (XML docs, naming, validation)
- .kiro/steering/Applications/AITooling/app-architecture.md (MLflow, model governance)"
```

---

## 📋 Kiro Prompt Templates

### Code Generation
```
"Generate [Entity/Command/Query] following WealthAndFiduciary standards:
- Clean Architecture ([Domain/Application/Infrastructure/API] layer)
- SOLID principles (SRP, OCP, LSP, ISP, DIP)
- XML documentation on all public members
- FluentValidation for validation
- Proper error handling with custom exceptions
- Async/await for I/O operations
- Null safety (nullable reference types)
Track this in MLflow experiment 'kiro-code-generation'"
```

### Test Generation
```
"Generate tests following WealthAndFiduciary testing standards:
- Property-based tests with FsCheck (100 iterations minimum)
- Unit tests with xUnit, Moq, FluentAssertions
- Integration tests with WebApplicationFactory
- Test naming: MethodName_Scenario_ExpectedBehavior
- Target 80% coverage for Domain/Application layers
- Include edge cases and error scenarios
Track this in MLflow experiment 'kiro-test-generation'"
```

### Code Review
```
"Review this code for WealthAndFiduciary standards compliance:
- Clean Architecture layers respected?
- SOLID principles followed?
- XML documentation present?
- Error handling proper?
- Tests adequate (80% coverage)?
- Security baseline followed (JWT, RBAC, encryption)?
Provide specific line numbers and actionable feedback"
```

### Bug Analysis
```
"Analyze this bug following WealthAndFiduciary standards:
- Root cause analysis
- Which layer is affected? (Domain/Application/Infrastructure/API)
- Does it violate SOLID principles?
- What tests should have caught this?
- How to prevent in future?
Track this in MLflow experiment 'kiro-bug-analysis'"
```

### Post-Mortem Generation
```
"Generate post-mortem following BUGFIX_TEMPLATE.md:
- Bug description and severity
- Root cause (which layer, which principle violated)
- Fix applied (code changes)
- Prevention (tests added, process improvements)
- Follow WealthAndFiduciary documentation standards
Track this in MLflow experiment 'kiro-post-mortem'"
```

---

## 🧪 Testing Pyramid (Mandatory)

```
        /\
       /  \      E2E/System Tests (Few)
      /____\
     /      \    Integration Tests (Some)
    /________\
   /          \  Unit Tests (Many)
  /____________\
 /              \ Property-Based Tests (Foundation)
/________________\
```

**Coverage Requirements:**
- Domain: 80% minimum
- Application: 80% minimum
- Infrastructure: 70% minimum
- API: 70% minimum

---

## 🏗️ Clean Architecture Layers

```
API → Application → Domain
 ↓       ↓
Infrastructure → Domain
```

**Dependency Rule:** Dependencies point inward only!

**Layer Responsibilities:**
- **Domain**: Entities, enums, value objects (no dependencies)
- **Application**: Commands, queries, DTOs, interfaces (depends on Domain)
- **Infrastructure**: DbContext, repositories, services (depends on Domain + Application)
- **API**: Controllers, middleware (depends on Application + Infrastructure)

---

## 🔧 SOLID Principles (Mandatory)

- **SRP**: One responsibility per class/method
- **OCP**: Extend via configuration, not modification
- **LSP**: Proper inheritance with BaseEntity
- **ISP**: Specific interfaces (IUserService, IRoleService)
- **DIP**: Depend on abstractions, inject dependencies

---

## 📊 MLflow Commands (AITooling Standard)

### Start MLflow Server
```powershell
mlflow server --host 127.0.0.1 --port 5000
```

### Create Experiment
```powershell
mlflow experiments create -n "kiro-code-generation"
mlflow experiments create -n "kiro-test-generation"
mlflow experiments create -n "kiro-code-review"
mlflow experiments create -n "kiro-bug-analysis"
mlflow experiments create -n "kiro-post-mortem"
```

### View MLflow UI
```
http://localhost:5000
```

---

## 🎯 Model Governance Checklist (AITooling Standard)

### For Every AI "Model" (Prompt):
- [ ] Register in MLflow Model Registry
- [ ] Create model card (documentation)
- [ ] Test in development environment
- [ ] Validate in staging environment
- [ ] Get approval from tech lead
- [ ] Deploy to production
- [ ] Monitor performance
- [ ] Version control (v1.0, v1.1, v2.0)

---

## 📝 Code Quality Checklist

### Before Committing:
- [ ] XML documentation on all public members
- [ ] No magic numbers or strings
- [ ] Proper error handling (try-catch)
- [ ] Logging at appropriate levels
- [ ] No sensitive data in logs
- [ ] Async/await used correctly
- [ ] Null checks where needed
- [ ] Tests written and passing (80% coverage)
- [ ] Code follows naming conventions
- [ ] No compiler warnings

---

## 🔒 Security Baseline (Mandatory)

- **Authentication**: JWT Bearer tokens
- **Authorization**: RBAC (role-based access control)
- **Data Protection**: AES-256 encryption for PII
- **Password Hashing**: PBKDF2 with 100,000 iterations
- **Audit Logging**: All operations logged with correlation IDs
- **Never Log**: Passwords, tokens, PII, encryption keys

---

## 📚 Essential Files to Read

### Before Starting:
1. `.kiro/steering/wealth-and-fiduciary-architecture.md` (30 min)
2. `.kiro/steering/wealth-and-fiduciary-testing-standards.md` (20 min)
3. `.kiro/steering/wealth-and-fiduciary-coding-standards.md` (20 min)
4. `.kiro/steering/Applications/AITooling/app-architecture.md` (15 min)

**Total Reading Time: ~90 minutes**

---

## 🚀 Quick Start (5 Minutes)

### Day 1: Setup
```powershell
# 1. Install MLflow
pip install mlflow

# 2. Start MLflow server
mlflow server --host 127.0.0.1 --port 5000

# 3. Create experiments
mlflow experiments create -n "kiro-code-generation"

# 4. Test Kiro with standards
"Generate a simple Entity following WealthAndFiduciary standards"
```

### Day 2: First Feature
```powershell
# 1. Generate code with Kiro (reference standards)
"Generate Transaction entity following WealthAndFiduciary standards"

# 2. Generate tests with Kiro
"Generate tests for Transaction entity (80% coverage, FsCheck)"

# 3. Review with Kiro
"Review Transaction entity for WealthAndFiduciary compliance"

# 4. Track in MLflow
# (Kiro does this automatically if you mention MLflow in prompt)
```

---

## 💡 Pro Tips

### 1. Always Reference Standards
```
❌ "Generate a user entity"
✅ "Generate a User entity following WealthAndFiduciary architecture standards (Clean Architecture, SOLID, XML docs)"
```

### 2. Be Specific About Layer
```
❌ "Generate a command"
✅ "Generate a CreateUserCommand in Application layer following CQRS pattern with MediatR"
```

### 3. Specify Testing Requirements
```
❌ "Generate tests"
✅ "Generate tests following testing pyramid: FsCheck property tests (100 iterations), xUnit unit tests (80% coverage), WebApplicationFactory integration tests"
```

### 4. Track Everything in MLflow
```
✅ "Track this in MLflow experiment 'kiro-code-generation'"
✅ "Log metrics: lines_generated, duration_seconds, code_quality_score"
```

### 5. Version Control Prompts
```
✅ Register prompt in MLflow Model Registry
✅ Create model card with documentation
✅ Version: v1.0, v1.1, v2.0
✅ Track performance over time
```

---

## 📊 Success Metrics

### Track These in MLflow:
- **Time Savings**: Hours saved per feature
- **Code Quality**: Score out of 10 (human review)
- **Standards Compliance**: Percentage (automated checks)
- **Test Coverage**: Percentage (Domain/Application/Infrastructure/API)
- **Bug Reduction**: Percentage fewer bugs
- **Documentation**: Percentage with XML docs

### Target Metrics:
- Time Savings: 50% (5 hours → 2.5 hours)
- Code Quality: 8.5/10
- Standards Compliance: 95%
- Test Coverage: 85%
- Bug Reduction: 30%
- Documentation: 100%

---

## 🆘 Troubleshooting

### Kiro Not Following Standards?
```
✅ Add explicit reference to steering files in prompt
✅ Be more specific about requirements
✅ Show example of expected output
```

### Tests Not Passing?
```
✅ Ask Kiro to analyze test failures
✅ Check if code follows SOLID principles
✅ Verify test coverage meets requirements (80%)
```

### MLflow Not Tracking?
```
✅ Ensure MLflow server is running (http://localhost:5000)
✅ Mention MLflow explicitly in Kiro prompt
✅ Check experiment name is correct
```

### Standards Violations?
```
✅ Run Kiro code review hook (automatic)
✅ Reference specific steering file
✅ Ask Kiro to fix violations
```

---

## 🎉 Remember

1. **AI Augments, Not Replaces**: You're the expert, AI is your assistant
2. **Standards First**: Always reference WealthAndFiduciary standards
3. **Measure Everything**: Track all experiments in MLflow
4. **Governance Matters**: Register prompts, create model cards, get approval
5. **Continuous Improvement**: Iterate on prompts, track performance, refine

---

**Print this card and keep it at your desk!** 📄

**Questions?** Ask Kiro and reference the steering files! 😊
