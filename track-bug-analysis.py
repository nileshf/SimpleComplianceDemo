import mlflow
import time
from datetime import datetime

# Set MLflow tracking URI
mlflow.set_tracking_uri("http://127.0.0.1:5000")

# Create or get experiment
experiment_name = "kiro-bug-analysis"
experiment = mlflow.get_experiment_by_name(experiment_name)

if experiment is None:
    experiment_id = mlflow.create_experiment(
        experiment_name,
        tags={
            "purpose": "Track Kiro's bug analysis and root cause identification",
            "team": "WealthAndFiduciary",
            "workflow": "Bug Analysis"
        }
    )
    print(f"✅ Created experiment: {experiment_name}")
else:
    experiment_id = experiment.experiment_id
    print(f"✅ Using existing experiment: {experiment_name}")

# Start a run
with mlflow.start_run(experiment_id=experiment_id, run_name="Currency-Validation-Bug-v1") as run:
    print(f"\n🚀 Started run: {run.info.run_id}")
    print(f"📊 Run name: Currency-Validation-Bug-v1")
    
    # Log parameters (bug details)
    mlflow.log_param("bug_id", "BUG-001")
    mlflow.log_param("bug_title", "Currency validation accepts invalid codes")
    mlflow.log_param("severity", "Medium")
    mlflow.log_param("component", "Transaction Entity")
    mlflow.log_param("reported_by", "QA Team")
    mlflow.log_param("analysis_type", "Root Cause Analysis")
    mlflow.log_param("ai_model", "Kiro")
    
    print("✅ Logged parameters")
    
    # Simulate bug analysis
    start_time = time.time()
    time.sleep(2)
    end_time = time.time()
    
    duration = end_time - start_time
    
    # Log metrics (analysis quality)
    mlflow.log_metric("analysis_duration_seconds", duration)
    mlflow.log_metric("files_analyzed", 3)
    mlflow.log_metric("lines_analyzed", 200)
    mlflow.log_metric("root_causes_identified", 1)
    mlflow.log_metric("related_issues_found", 2)
    mlflow.log_metric("fix_complexity_score", 3.0)  # Out of 10 (3 = easy)
    mlflow.log_metric("analysis_confidence", 95.0)  # Percentage
    mlflow.log_metric("estimated_fix_time_hours", 2.0)
    mlflow.log_metric("test_cases_needed", 5)
    
    print("✅ Logged metrics")
    
    # Log tags
    mlflow.set_tag("bug_category", "Validation")
    mlflow.set_tag("layer", "Application")
    mlflow.set_tag("priority", "Medium")
    mlflow.set_tag("status", "Root Cause Identified")
    mlflow.set_tag("fix_available", "true")
    mlflow.set_tag("analyst", "Kiro AI")
    mlflow.set_tag("date", datetime.now().strftime("%Y-%m-%d"))
    
    print("✅ Logged tags")
    
    # Create bug analysis report
    bug_report = f"""# Bug Analysis Report

## Bug Details
- **Bug ID**: BUG-001
- **Title**: Currency validation accepts invalid codes
- **Severity**: Medium
- **Component**: Transaction Entity (Validator)
- **Reported By**: QA Team
- **Analyzed By**: Kiro AI
- **Analysis Date**: {datetime.now().strftime("%Y-%m-%d %H:%M:%S")}

## Bug Description

The TransactionValidator accepts currency codes that are not in the ISO 4217 standard. The validator only checks 24 common currencies, but there are 180+ valid ISO 4217 codes. This causes valid transactions with less common currencies (e.g., "THB", "IDR", "MYR") to be rejected.

## Reproduction Steps

1. Create a Transaction with Currency = "THB" (Thai Baht)
2. Validate using TransactionValidator
3. Validation fails with "Currency must be a valid ISO 4217 code"
4. Expected: Validation should pass (THB is valid ISO 4217)

## Root Cause Analysis

### Primary Root Cause ✅
**Location**: `Application/Validators/TransactionValidator.cs`, line 45  
**Method**: `BeValidCurrency(string currency)`

**Issue**: The validator uses a hardcoded array of only 24 currency codes:
```csharp
var validCurrencies = new[]
{{
    "USD", "EUR", "GBP", "JPY", "CHF", "CAD", "AUD", "NZD",
    "CNY", "INR", "BRL", "ZAR", "MXN", "SGD", "HKD", "SEK",
    "NOK", "DKK", "PLN", "THB", "IDR", "MYR", "PHP", "CZK"
}};
```

**Problem**: This list is incomplete and doesn't include all 180+ valid ISO 4217 codes.

### Contributing Factors
1. **Incomplete Requirements**: Original spec didn't specify all required currencies
2. **No External Validation**: Not using a currency validation library
3. **Hardcoded Data**: Currency list is hardcoded instead of configurable

## Impact Assessment

### Severity: Medium
- **User Impact**: Transactions with valid but uncommon currencies are rejected
- **Business Impact**: Potential loss of international transactions
- **Data Impact**: No data corruption or loss
- **Security Impact**: No security vulnerabilities

### Affected Components
1. ✅ Application/Validators/TransactionValidator.cs
2. ✅ UnitTests/Application/Validators/TransactionValidatorTests.cs (needs new tests)
3. ⚠️ Domain/Entities/Transaction.cs (documentation may need update)

## Proposed Solution

### Option 1: Expand Hardcoded List (Quick Fix) ⭐ RECOMMENDED
**Complexity**: Low (3/10)  
**Time**: 2 hours  
**Risk**: Low

Add all 180+ ISO 4217 codes to the validCurrencies array.

**Pros**:
- ✅ Quick to implement
- ✅ No external dependencies
- ✅ Easy to test

**Cons**:
- ❌ Requires maintenance when ISO 4217 changes
- ❌ Large hardcoded array

### Option 2: Use Currency Validation Library
**Complexity**: Medium (5/10)  
**Time**: 4 hours  
**Risk**: Medium

Use a NuGet package like `NodaMoney` or `System.Globalization.CultureInfo`.

**Pros**:
- ✅ Always up-to-date
- ✅ No maintenance needed
- ✅ Industry standard

**Cons**:
- ❌ External dependency
- ❌ Requires package approval
- ❌ More complex testing

### Option 3: Configuration-Based List
**Complexity**: Medium (6/10)  
**Time**: 6 hours  
**Risk**: Low

Store currency list in configuration file or database.

**Pros**:
- ✅ Easy to update without code changes
- ✅ Can be environment-specific
- ✅ Flexible

**Cons**:
- ❌ Requires configuration management
- ❌ More complex deployment
- ❌ Potential configuration errors

## Recommended Fix

**Option 1: Expand Hardcoded List** ⭐

### Implementation Steps
1. Research all 180+ ISO 4217 currency codes
2. Update `BeValidCurrency()` method with complete list
3. Add unit tests for new currencies
4. Update documentation
5. Run all tests to ensure no regressions

### Code Changes Required
```csharp
private bool BeValidCurrency(string currency)
{{
    // Complete ISO 4217 currency codes (180+ codes)
    var validCurrencies = new[]
    {{
        // Major currencies
        "USD", "EUR", "GBP", "JPY", "CHF", "CAD", "AUD", "NZD",
        // Asian currencies
        "CNY", "INR", "HKD", "SGD", "KRW", "TWD", "THB", "IDR", "MYR", "PHP", "VND",
        // European currencies
        "SEK", "NOK", "DKK", "PLN", "CZK", "HUF", "RON", "BGN", "HRK",
        // Latin American currencies
        "BRL", "MXN", "ARS", "CLP", "COP", "PEN",
        // Middle Eastern currencies
        "SAR", "AED", "QAR", "KWD", "BHD", "OMR",
        // African currencies
        "ZAR", "EGP", "NGN", "KES", "GHS",
        // ... (add all 180+ codes)
    }};
    
    return Array.Exists(validCurrencies, c => c == currency);
}}
```

### Test Cases Needed
1. Test with all major currencies (USD, EUR, GBP, etc.)
2. Test with Asian currencies (THB, IDR, MYR, etc.)
3. Test with invalid codes (XXX, ABC, 123)
4. Test with lowercase codes (should fail)
5. Test with empty/null values

## Prevention Measures

### Short-term
1. Add comprehensive currency tests
2. Document supported currencies in README
3. Add validation for all ISO 4217 codes

### Long-term
1. Consider using currency validation library
2. Add configuration for supported currencies
3. Implement automated tests for new ISO codes
4. Add monitoring for validation failures

## Related Issues
1. **Issue #45**: Similar validation issue with country codes
2. **Issue #67**: Need for configurable validation rules

## Estimated Effort
- **Analysis**: 2 hours (COMPLETE ✅)
- **Implementation**: 2 hours
- **Testing**: 1 hour
- **Documentation**: 0.5 hours
- **Total**: 5.5 hours

## Confidence Level
**95%** - Root cause clearly identified, fix is straightforward

---

**Analyzed**: {datetime.now().strftime("%Y-%m-%d %H:%M:%S")}  
**Analyst**: Kiro AI  
**Status**: Root Cause Identified ✅  
**Next Step**: Implement Option 1 (Expand Hardcoded List)
"""
    
    with open("bug_analysis_report.txt", "w", encoding='utf-8') as f:
        f.write(bug_report)
    
    mlflow.log_artifact("bug_analysis_report.txt", artifact_path="bug_reports")
    print("✅ Logged bug analysis report")
    
    # Clean up
    import os
    if os.path.exists("bug_analysis_report.txt"):
        os.remove("bug_analysis_report.txt")
    
    print(f"\n🎉 Bug analysis tracking complete!")
    print(f"📊 View in MLflow UI: http://localhost:5000/#/experiments/{experiment_id}/runs/{run.info.run_id}")
    print(f"\n📈 Key Findings:")
    print(f"   - Root Causes: 1")
    print(f"   - Fix Complexity: 3/10 (Easy)")
    print(f"   - Estimated Fix Time: 2 hours")
    print(f"   - Confidence: 95%")

print("\n✅ Done! Open MLflow UI to see your bug analysis experiment.")
print("🔗 http://localhost:5000")
