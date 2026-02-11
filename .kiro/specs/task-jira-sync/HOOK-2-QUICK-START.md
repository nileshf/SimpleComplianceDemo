# Hook 2 Quick Start Guide

> **Status**: READY FOR EXECUTION  
> **Duration**: 20-30 minutes  
> **Objective**: Test Hook 2 automation (PR Created → Jira Transition)

---

## ⚡ Quick Start (5 Steps)

### 1️⃣ Create Branch
```bash
git checkout -b feature/DEMO-60-test-hook-2
echo "# Test Hook 2" > test-hook-2.md
git add test-hook-2.md
git commit -m "Test Hook 2 automation"
git push origin feature/DEMO-60-test-hook-2
```

### 2️⃣ Create PR
```bash
gh pr create \
  --title "Test Hook 2 - PR Created → Jira Transition" \
  --body "Testing Hook 2 automation"
```

### 3️⃣ Trigger Hook 2
- Open Kiro IDE
- Go to "Agent Hooks" section
- Find "sync-pr-to-jira" hook
- Click "Trigger" button
- Enter PR details and execute

### 4️⃣ Verify Jira
- Go to https://jira.example.com/browse/DEMO-60
- Check status: Should be "In Review"
- Check comments: Should have PR link

### 5️⃣ Verify tasks.md
```bash
grep "5.1.5" .kiro/specs/task-jira-sync/phase-5-tasks.md
# Expected: - [-] 5.1.5 Test Hook 2 with sample PR
```

---

## ✅ Success Checklist

- [ ] Branch created: `feature/DEMO-60-test-hook-2`
- [ ] PR created successfully
- [ ] Hook 2 triggered
- [ ] Jira status changed to "In Review"
- [ ] PR link added to Jira comment
- [ ] tasks.md status changed to `[-]`
- [ ] No errors in Hook 2 execution

---

## 📚 Full Documentation

For detailed instructions, see:
- **Execution Plan**: `HOOK-2-TEST-EXECUTION-PLAN.md`
- **Test Guide**: `phase-5-hook-2-test-guide.md`
- **Implementation**: `phase-5-hook-2-implementation.md`

---

## 🆘 Troubleshooting

### Jira Key Not Extracted
- Verify branch name contains `DEMO-60`
- Check branch name format: `feature/DEMO-60-test-hook-2`

### Jira Transition Fails
- Verify DEMO-60 exists in Jira
- Check Jira workflow has "In Review" status
- Verify you have permission to transition

### tasks.md Not Updated
- Verify file exists: `.kiro/specs/task-jira-sync/phase-5-tasks.md`
- Verify Jira key comment exists: `<!-- JIRA: DEMO-60 -->`
- Check file permissions

---

**Status**: ✅ READY TO START  
**Next**: Follow HOOK-2-TEST-EXECUTION-PLAN.md for detailed steps

