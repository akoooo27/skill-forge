A makerspace loans tools to members. A tool cannot be checked out while under maintenance, and a member may have no more than three active loans. Review and refactor the small function so these rules are enforced in the domain operation. Explain how concurrent checkout attempts should be handled. You may assume the storage layer supports transactions and uniqueness constraints, but do not assume any unstated business rule. Answer in at most 360 words.

```python
def checkout(db, member_id, tool_id):
    tool = db.get_tool(tool_id)
    loans = db.loans_for(member_id)
    if tool is None or len(loans) >= 3:
        return False
    db.insert_loan(member_id, tool_id)
    tool.checked_out = True
    db.save(tool)
    return True
```
