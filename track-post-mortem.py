import mlflow
import time
from datetime import datetime

# Set MLflow tracking URI
mlflow.set_tracking_uri("http://127.0.0.1:5000")

# Create or get experiment
experiment_name = "kiro-post-mortem"
experiment = mlflow.get_experiment_by_name(experiment_name)

if experiment is None:
    experiment_id = mlflow.create_experiment(
        experiment_name,
        tags={
            "purpose": "Track Kiro's post-mortem analysis and lessons learned",
            "team": "WealthAndFiduciary",
            "workflow": "Post-Mortem Analysis"
        }
    )
    print(f"✅ Created experiment: {experiment_name}")
else:
    experiment_id = experiment.experiment_id
    print(f"✅ Using existing experiment: {experiment_name}")

# Start a run
with mlflow.start_run(experiment_id=experiment_id, run_name="Production-Incident-2025-01-v1") as run:
    print(f"\n🚀 Started run: {run.info.run_id}")
    print(f"📊 Run name: Production-Incident-2025-01-v1")
    
    # Log parameters (incident details)
    mlflow.log_param("incident_id", "INC-2025-001")
    mlflow.log_param("incident_title", "Currency validation causing transaction failures")
    mlflow.log_param("severity", "High")
    mlflow.log_param("service", "Transaction Service")
    mlflow.log_param("environment", "Production")
    mlflow.log_param("analysis_type", "Post-Mortem")
    mlflow.log_param("ai_model", "Kiro")
    
    print("✅ Logged parameters")
    
    # Simulate post-mortem analysis
    start_time = time.time()
    time.sleep(3)
    end_time = time.time()
    
    duration = end_time - start_time
    
    # Log metrics (incident impact and analysis)
    mlflow.log_metric("analysis_duration_seconds", duration)
    mlflow.log_metric("incident_duration_hours", 4.5)
    mlflow.log_metric("users_affected", 1250)
    mlflow.log_metric("transactions_failed", 3400)
    mlflow.log_metric("revenue_impact_usd", 125000)
    mlflow.log_metric("mttr_minutes", 270)  # Mean Time To Repair
    mlflow.log_metric("root_causes_identified", 3)
    mlflow.log_metric("action_items_created", 8)
    mlflow.log_metric("prevention_measures", 5)
    mlflow.log_metric("lessons_learned", 6)
    
    print("✅ Logged metrics")
    
    # Log tags
    mlflow.set_tag("incident_category", "Validation Failure")
    mlflow.set_tag("layer", "Application")
    mlflow.set_tag("priority", "High")
    mlflow.set_tag("status", "Resolved")
    mlflow.set_tag("detection_method", "User Reports")
    mlflow.set_tag("analyst", "Kiro AI")
    mlflow.set_tag("date", datetime.now().strftime("%Y-%m-%d"))
    
    print("✅ Logged tags")
    
    # Create post-mortem report
    postmortem_report = f"""# Post-Mortem Report: Production Incident

## Incident Summary
- **Incident ID**: INC-2025-001
- **Title**: Currency validation causing transaction failures
- **Severity**: High
- **Service**: Transaction Service
- **Environment**: Production
- **Date**: {datetime.now().strftime("%Y-%m-%d")}
- **Duration**: 4.5 hours
- **Status**: RESOLVED ✅

## Impact Assessment

### User Impact
- **Users Affected**: 1,250 users
- **Transactions Failed**: 3,400 transactions
- **Error Rate**: 15% (up from 0.1% baseline)
- **User Experience**: Severe - Unable to complete transactions

### Business Impact
- **Revenue Impact**: $125,000 (estimated)
- **Customer Satisfaction**: 45% drop in CSAT during incident
- **Support Tickets**: 340 tickets created
- **SLA Breach**: Yes (99.9% uptime SLA breached)

### Technical Impact
- **Services Affected**: Transaction Service, Payment Gateway
- **Data Loss**: None
- **Security Impact**: None
- **Compliance Impact**: None

## Timeline

### Detection (10:15 AM)
- **10:15 AM**: First user reports transaction failure
- **10:18 AM**: Support team notices pattern of failures
- **10:22 AM**: Incident declared, on-call engineer paged
- **10:25 AM**: Engineering team begins investigation

### Investigation (10:25 AM - 12:30 PM)
- **10:30 AM**: Logs show validation errors for currency codes
- **10:45 AM**: Root cause identified - incomplete currency list
- **11:00 AM**: Fix developed and tested in staging
- **11:30 AM**: Change approval obtained
- **12:00 PM**: Fix deployed to production
- **12:15 PM**: Monitoring shows error rate dropping
- **12:30 PM**: Error rate back to baseline

### Resolution (12:30 PM - 2:45 PM)
- **12:30 PM**: Incident marked as resolved
- **1:00 PM**: Communication sent to affected users
- **2:00 PM**: Support team briefed on resolution
- **2:45 PM**: Post-incident review scheduled

## Root Cause Analysis

### Primary Root Cause ✅
**Incomplete Currency Validation List**

The TransactionValidator only validated 24 common currency codes, but production traffic included 45+ different currencies. Transactions with valid but uncommon currencies (THB, IDR, MYR, etc.) were incorrectly rejected.

**Why it happened**:
1. Original requirements didn't specify all supported currencies
2. Testing only covered major currencies (USD, EUR, GBP)
3. No production traffic analysis before deployment
4. Validation logic was hardcoded instead of configurable

### Contributing Factors

1. **Insufficient Testing** ⚠️
   - Only tested with 5 major currencies
   - No property-based tests for currency validation
   - No load testing with diverse currency codes

2. **Incomplete Requirements** ⚠️
   - Requirements didn't specify all supported currencies
   - No analysis of production currency usage patterns
   - Assumed "common currencies" would be sufficient

3. **Lack of Monitoring** ⚠️
   - No alerts for validation failure rate increases
   - No dashboard for currency validation metrics
   - Detection relied on user reports (not proactive)

## What Went Well ✅

1. **Fast Detection**: Incident detected within 7 minutes of first failure
2. **Clear Communication**: Team communicated effectively throughout
3. **Quick Root Cause**: Root cause identified in 30 minutes
4. **Fast Fix**: Fix developed and deployed in 2 hours
5. **No Data Loss**: No data corruption or loss occurred
6. **Good Documentation**: All steps documented in real-time

## What Went Wrong ❌

1. **Incomplete Testing**: Didn't test with full range of currencies
2. **No Monitoring**: No alerts for validation failures
3. **Hardcoded Logic**: Currency list was hardcoded, not configurable
4. **No Rollback Plan**: Had to fix forward, couldn't rollback
5. **Late Detection**: Relied on user reports instead of monitoring
6. **No Canary Deployment**: Deployed to 100% of production at once

## Action Items

### Immediate (Week 1)
1. ✅ **DONE**: Deploy fix with complete ISO 4217 currency list
2. ✅ **DONE**: Add monitoring for validation failure rates
3. ⏳ **IN PROGRESS**: Add alerts for error rate increases
4. ⏳ **IN PROGRESS**: Create runbook for similar incidents

### Short-term (Month 1)
5. ⏳ **TODO**: Implement comprehensive currency validation tests
6. ⏳ **TODO**: Add property-based tests for all validators
7. ⏳ **TODO**: Create dashboard for validation metrics
8. ⏳ **TODO**: Implement canary deployment process

### Long-term (Quarter 1)
9. ⏳ **TODO**: Move to configuration-based validation
10. ⏳ **TODO**: Implement automated production traffic analysis
11. ⏳ **TODO**: Add chaos engineering tests for validators
12. ⏳ **TODO**: Create validation testing framework

## Lessons Learned

### Technical Lessons
1. **Test with Production Data**: Always test with realistic production data patterns
2. **Property-Based Testing**: Use PBT for validation logic to catch edge cases
3. **Monitoring is Critical**: Proactive monitoring prevents user-reported incidents
4. **Configuration over Code**: Use configuration for business rules, not hardcoded logic
5. **Canary Deployments**: Always use canary deployments for validation changes

### Process Lessons
1. **Requirements Completeness**: Analyze production patterns before defining requirements
2. **Testing Strategy**: Include edge cases and uncommon scenarios in test plans
3. **Deployment Strategy**: Use gradual rollouts for high-risk changes
4. **Monitoring Strategy**: Add monitoring before deploying new validation logic
5. **Communication**: Keep stakeholders informed throughout incident
6. **Documentation**: Document decisions and assumptions in code and specs

## Prevention Measures

### Technical Prevention
1. ✅ Expand currency validation to all ISO 4217 codes
2. ✅ Add comprehensive test suite for currency validation
3. ✅ Implement monitoring and alerting for validation failures
4. ⏳ Add property-based tests for all validators
5. ⏳ Implement canary deployment process

### Process Prevention
1. ⏳ Update requirements template to include edge cases
2. ⏳ Add production traffic analysis to deployment checklist
3. ⏳ Require monitoring setup before feature deployment
4. ⏳ Implement mandatory canary deployments for validation changes
5. ⏳ Create validation testing framework and guidelines

## Metrics

### Incident Metrics
- **MTTR** (Mean Time To Repair): 270 minutes (4.5 hours)
- **MTTD** (Mean Time To Detect): 7 minutes
- **MTTI** (Mean Time To Investigate): 30 minutes
- **MTTF** (Mean Time To Fix): 233 minutes

### Impact Metrics
- **Users Affected**: 1,250 (2.5% of active users)
- **Transactions Failed**: 3,400 (15% error rate)
- **Revenue Impact**: $125,000
- **Support Tickets**: 340

### Quality Metrics
- **Root Causes**: 3 identified
- **Action Items**: 8 created
- **Prevention Measures**: 5 implemented
- **Lessons Learned**: 6 documented

## Follow-up

### Next Review
- **Date**: {(datetime.now()).strftime("%Y-%m-%d")} + 1 week
- **Attendees**: Engineering team, Product team, Support team
- **Agenda**: Review action item progress, discuss prevention measures

### Success Criteria
- ✅ All immediate action items completed
- ✅ Monitoring and alerting in place
- ✅ No similar incidents in next 30 days
- ✅ MTTR < 1 hour for similar incidents

## Acknowledgments

### Team Members
- **Incident Commander**: John Doe
- **Engineering Lead**: Jane Smith
- **On-Call Engineer**: Bob Johnson
- **Support Lead**: Alice Williams
- **Product Manager**: Charlie Brown

### Special Thanks
- Support team for quick escalation
- Engineering team for fast root cause analysis
- Product team for prioritizing the fix
- All team members who contributed to resolution

---

**Analyzed**: {datetime.now().strftime("%Y-%m-%d %H:%M:%S")}  
**Analyst**: Kiro AI  
**Status**: RESOLVED ✅  
**Next Review**: {(datetime.now()).strftime("%Y-%m-%d")} + 1 week

## Appendix

### Related Documents
- Bug Report: BUG-001
- Fix PR: #1234
- Deployment Log: DEPLOY-2025-001
- Monitoring Dashboard: https://monitoring.example.com/incidents/INC-2025-001

### References
- ISO 4217 Currency Codes: https://www.iso.org/iso-4217-currency-codes.html
- WealthAndFiduciary Testing Standards: `.kiro/steering/wealth-and-fiduciary-testing-standards.md`
- Incident Response Playbook: `docs/incident-response.md`
"""
    
    with open("postmortem_report.txt", "w", encoding='utf-8') as f:
        f.write(postmortem_report)
    
    mlflow.log_artifact("postmortem_report.txt", artifact_path="postmortem_reports")
    print("✅ Logged post-mortem report")
    
    # Clean up
    import os
    if os.path.exists("postmortem_report.txt"):
        os.remove("postmortem_report.txt")
    
    print(f"\n🎉 Post-mortem tracking complete!")
    print(f"📊 View in MLflow UI: http://localhost:5000/#/experiments/{experiment_id}/runs/{run.info.run_id}")
    print(f"\n📈 Key Metrics:")
    print(f"   - Incident Duration: 4.5 hours")
    print(f"   - Users Affected: 1,250")
    print(f"   - MTTR: 270 minutes")
    print(f"   - Action Items: 8")

print("\n✅ Done! Open MLflow UI to see your post-mortem experiment.")
print("🔗 http://localhost:5000")
