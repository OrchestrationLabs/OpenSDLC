# Classify risk and route reviews

## v0.1

- [ ] 1.1 Collect example changes with expected levels before writing a rule. Include at least twenty dangerous changes of one line or one file, and changes that hide behind a rename, a deletion, a file mode, a link or a generated file.
- [ ] 1.2 Add the versioned rules for Area, Kind, Undo, Proof, Size and Surprise, and the escalation table. Test exact boundaries, renames, overlapping rules, every cell of the level table and both "two answers" rules.
- [ ] 1.3 Add the area map with the proposal for a new project and its confirmation. Test that nothing is low before it and that a built-in area cannot be lowered.
- [ ] 1.4 Evaluate plan and actual evidence. Test every question as answered, not analysed, not due yet, and due but missing. Keep every answer with its reason and invalidate superseded decisions.
- [ ] 1.5 Wire the inbox to the [authenticated operator](../authenticate-local-operator/tasks.md). Show damage and chance with their deciding answers first. Test denial, unknowns, timeout and the separate confirmation of critical reasons.

## v0.2

- [ ] 2.1 Add parsers for C# and TypeScript behind a port. Compare them with the patterns on the examples, and keep the higher level.
- [ ] 2.2 Add Reach, Difficulty, coverage of the changed lines and the history of reverted files. Test code in another module, shared code and an unsupported language.
- [ ] 2.3 Replay past changes before new rules apply. Record misses and add each one to the examples.
- [ ] 2.4 Show a random tenth of the changes that continued without a review. Report the misses found this way beside those found by reverts.
