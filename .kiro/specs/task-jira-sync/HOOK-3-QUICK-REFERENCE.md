# Hook 3 Quick Reference Card

> **Hook Name**: Sync Merge to Jira  
> **Trigger**: GitHub PR Merged to Main  
> **Status**: ✅ READY FOR TESTING  
> **Complexity**: Medium-High

---

## 🎯 What Hook 3 Does

When a GitHub PR is merged to the main branch, Hook 3 automatically:

1. ✅ Extracts Jira key from branch name (e.g., `DEMO-60`)
2. ✅ Transitions Jira issue to "Done" status
3. ✅ Adds merge commit link to Jira comment
4. ✅ Updates tasks.md status to `[x]` (Completed)
5. ✅ Creates Confluence entry in "Completed Features" page

---

## 📋 Hook 3 Workflow

```
GitHub PR Merged to Main
    ↓
Extract Jira Key: DEMO-60
    ↓
Transition Jira to "Done"
    ↓
Add Merge Commit Link
    ↓
Update tasks.md to [x]
    ↓
Create Confluence Entry
    ↓
✅ Complete
```

---

## 🔧 Configuration

**File**: `.kiro/hooks/sync-merge-to-jira.json`

**Event Type**: `userTriggered`

**Action Type**: `askAgent`

**Key Operations**:
- Extract Jira key using regex: `[A-Z]+-\d+`
- Get available transitions
- Find "Done" transition
- Execute transition with merge details
- Update tasks.md status
- Search Confluence
- Create Confluence entry

---

## 📊 Comparison with Hook 2

| Aspect | Hook 2 | Hook 3 |
|--------|--------|--------|
| **Trigger** | PR Created | PR Merged |
| **Jira Status** | "In Review" | "Done" |
| **tasks.md Status** | `[-]` | `[x]` |
| **Confluence** | No | Yes |
| **Complexity** | Medium | Medium-High |

---

## 🧪 Testing Hook 3

### Prerequisites
- [ ] Jira issue DEMO-60 in "In Review" status
- [ ] tasks.md has task with status `[-]` and `<!-- JIRA: DEMO-60 -->`
- [ ] GitHub PR ready to merge
- [ ] Confluence "Completed Features" page exists

### Test Steps
1. Verify pre-test state (5 min)
2. Merge PR to main (5 min)
3. Trigger Hook 3 (5 min)
4. Verify Jira transition (10 min)
5. Verify tasks.md update (5 min)
6. Verify Confluence entry (10 min)
7. Verify audit trail (5 min)

**Total Duration**: 30-45 minutes

### Success Criteria
- ✅ DEMO-60 transitioned to "Done"
- ✅ Merge commit link in Jira comment
- ✅ tasks.md status changed to `[x]`
- ✅ Confluence entry created
- ✅ All links functional
- ✅ Complete audit trail

---

## 🔗 Key Files

### Configuration
- `.kiro/hooks/sync-merge-to-jira.json` - Hook 3 configuration

### Documentation
- `phase-5-hook-3-implementation.md` - Implementation details
- `phase-5-hook-3-test-guide.md` - Test execution guide
- `PHASE-5-HOOK-3-SUMMARY.md` - Completion summary

### Reference
- `phase-5-hook-2-implementation.md` - Hook 2 reference
- `PHASE-5-ROADMAP.md` - Overall roadmap

---

## 🚀 Quick Start

### To Test Hook 3

1. **Prepare**
   ```bash
   # Verify Jira issue DEMO-60 is in "In Review"
   # Verify tasks.md has task with DEMO-60
   # Verify PR is ready to merge
   ```

2. **Merge PR**
   ```bash
   # Via GitHub UI:
   # 1. Go to PR page
   # 2. Click "Merge pull request"
   # 3. Click "Confirm merge"
   # 4. Click "Delete branch"
   ```

3. **Trigger Hook 3**
   ```
   1. Open Kiro IDE
   2. Go to "Agent Hooks"
   3. Find "Sync Merge to Jira"
   4. Click "Trigger"
   5. Enter merge details
   6. Click "Execute"
   ```

4. **Verify Results**
   ```bash
   # Check Jira: DEMO-60 should be "Done"
   # Check tasks.md: Status should be [x]
   # Check Confluence: Entry should be created
   ```

---

## 🐛 Common Issues

### Issue: Jira Transition Failed
- **Check**: Jira permissions, API token, available transitions
- **Fix**: Verify "Done" transition available, retry

### Issue: tasks.md Not Updated
- **Check**: File path, Jira key comment, file format
- **Fix**: Verify `<!-- JIRA: DEMO-60 -->` comment exists

### Issue: Confluence Entry Not Created
- **Check**: "Completed Features" page exists, permissions
- **Fix**: Create page manually if needed

### Issue: Hook Timeout
- **Check**: Network connectivity, API rate limits
- **Fix**: Wait 5 minutes, retry

---

## 📈 Phase 5 Progress

| Phase | Status | Tasks |
|-------|--------|-------|
| 5.1 Hook 2 | ✅ COMPLETE | 5/5 |
| 5.2 Hook 3 | ✅ COMPLETE | 5/5 |
| 5.3 Hook 4 | 🔄 QUEUED | 0/7 |
| 5.4 MCP Testing | 🔄 QUEUED | 0/5 |
| 5.5 E2E Testing | 🔄 QUEUED | 0/6 |

**Overall**: 40% Complete (10/28 tasks)

---

## 📞 Need Help?

- **Implementation Details**: See `phase-5-hook-3-implementation.md`
- **Test Execution**: See `phase-5-hook-3-test-guide.md`
- **Troubleshooting**: See `phase-5-hook-3-test-guide.md` Troubleshooting section
- **Overall Roadmap**: See `PHASE-5-ROADMAP.md`

---

## ✅ Status

**Hook 3 Implementation**: ✅ COMPLETE  
**Ready for Testing**: ✅ YES  
**Test Duration**: 30-45 minutes  
**Next Phase**: Phase 5.3 (Hook 4)

