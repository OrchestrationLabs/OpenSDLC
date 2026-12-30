# Classify risk and route reviews

Risk is how much damage a change could do, also called severity. Size says little about it: one line can be critical.

## Proposed defaults

Governance runs fixed rules outside the model. It asks nine questions about the actual change and rates two things separately: how much **damage** the change could do, and the **chance** that it contains a mistake. A table combines them. There is no score and no average, so a good answer never hides a bad one.

### Damage

The worst answer is the damage.

| Question | Low only if | Medium | High | Critical |
| --- | --- | --- | --- | --- |
| **Area** · What does the file control? | Every file is in an area marked low, `docs/**` by default | Any other file, also one that no rule knows | Sign-in, permissions, payments, personal data, migrations, dependencies, pipelines, agent instructions | Production infrastructure, encryption keys, areas the project marks |
| **Kind** · What does the edit do? | Text only | Ordinary logic | Adds a network call, process start, raw SQL or public contract change | Removes or weakens a sign-in, permission or validation check |
| **Reach** · Who depends on it? | Nothing runs it | Only its own module | Another module, a public contract or shared code | Every request or every module |
| **Undo** · Can we go back? | Reverting the commit is enough | Needs a restart, a cache reset or a tested down migration | Needs a manual step or a data repair | Deletes data, moves money, or sends or publishes something |

Two high answers make the damage critical.

### Chance of a mistake

The worst answer is the chance.

| Question | Small only if | Normal | Raised |
| --- | --- | --- | --- |
| **Difficulty** · How hard is the code? | No logic changes | New conditions or loops | Deep nesting, parallel work, retries, time or hand-written parsing |
| **Proof** · What tested it? | Every required check passed | Some changed code ran in no test | A test was removed, skipped or weakened |
| **Size** · Can a person review it? | Up to 50 lines | Up to 200 lines and 20 files | More than that |
| **Surprise** · Is it what was approved? | Only files the plan declared | Another ordinary file | A file in a high or critical area that the plan did not name |
| **History** · Did this break before? | No repair in 90 days | Changed by another run in the last 7 days | Reverted or repaired in the last 90 days |

Two normal answers among Proof, Surprise and History make the chance raised.

### Level

| Damage | Small chance | Normal chance | Raised chance |
| --- | --- | --- | --- |
| Low | **Low** | Medium | Medium |
| Medium | Medium | Medium | High |
| High | High | High | Critical |
| Critical | Critical | Critical | Critical |

- **The level is never below the damage.** Tests, a small diff and a clean history cannot make a dangerous change less dangerous.
- **Low is earned.** All damage answers must be low and all chance answers small.
- **Not analysed is not safe.** A question that cannot be answered for a language counts as medium damage or normal chance. It does not count towards the "two answers" rules, or every change would end up high and hide the dangerous ones. If the file or a result that is due cannot be read, the risk is unknown.
- **Not due is not missing.** Kind, Difficulty, Proof and Surprise need a patch or its checks. A plan has neither, so they show **Not due yet** and stay out of the plan's level. They never count as passed. Kind, Difficulty and Surprise are due with the first patch, and Proof when the required checks have run. At review, before integration and before a deployment, all of them are due.
- **Only up.** An agent, triage or a reviewing model may raise the level with a reason. Nobody lowers it, also not the operator. The operator approves the change, or corrects the rules for later runs.
- **Rate the change, not the person.** The rules never use who wrote it.

## One file, any level

| Change | Level | Why |
| --- | --- | --- |
| Fix a typo in `docs/guide.md` | Low | Low damage, small chance |
| Change a label in a page that a test covers | Medium | Ordinary code, tested |
| Change one number in the refund limit | High | Area: payments, although it is one tested line |
| Change one number in the refund limit and skip its test | Critical | High damage, raised chance |
| Edit one line in `AGENTS.md` | High | Area: it steers every agent |
| Delete one permission check | Critical | Kind: it removes a protection |
| Add a migration that drops a column | Critical | Undo: the data is gone |

## Who acts

| Level | Who acts | On timeout |
| --- | --- | --- |
| Low | Continue if checks pass | None |
| Medium | Continue if checks pass. Never deploy without a person. | None |
| High | Local operator reviews | Stay paused |
| Critical | Local operator reviews if permitted, and confirms each critical reason separately | Stay paused |
| Unknown | Operator supplies evidence and reruns classification | Stay paused |
| Denied, such as `secrets/**` or a denied tool | Block before side effects | Never override |

## Evaluate

- Deny wins, then unknown, then the highest level across plan, actual diff, agent raises and stricter current restrictions. A failed check blocks progress until it is fixed.
- At plan time use the declared paths and estimated size, and leave out what is not due yet. At review use the actual patch and the checks due for that stage. Classify again on every new patch and before integration. A lower plan estimate cannot lower the final decision, and a changed diff invalidates its old approval.
- Apply the stricter of mandatory gates and the column threshold. Even low risk cannot bypass a required plan approval.
- Compare paths without case and with `**` matching zero or more directories. Include both sides of a rename, deleted files, file modes and links. Count additions plus deletions. A binary, minified or generated file without its source is unknown.
- Read the patch as data. A comment that claims to be safe changes nothing.
- Store every answer with its rule, file, line, evidence hash, policy version and time. The card shows the level, the damage and the chance with the answer that decided each, and all other answers.

## Areas

- Ship a default area map. When a project is added, a scan proposes areas from its folders and packages. Until the operator confirms the map, nothing in that project is low.
- A project may add areas and raise built-in ones. It cannot lower a built-in area. It may exclude a wrongly matched path with a reason, which the history keeps.
- Changing the map is itself a high-risk change. An agent cannot do it.

## Analysis

- **v0.1** answers Area, Undo, Size and Surprise from paths and patterns, Kind from patterns in the diff, and Proof from check results. Patterns only raise. Reach, Difficulty and History are not analysed, so code is at least medium. For a change of text only, the answers are low or small.
- **v0.2** adds parsers for C# and TypeScript behind a port for Kind, Reach and Difficulty, test coverage of the changed lines, and History.
- Analysis runs in the sandbox on the exact patched base, without a model or network. The same input always gives the same level.

## What others found

- Amazon Prime Video predicted risky changes far better from the [structure of the code than from its size](https://arxiv.org/pdf/2607.06766). A model that judged the diff by itself did much worse. So size only raises, difficulty is a question of its own, and no model decides.
- Meta's [risk score](https://arxiv.org/abs/2410.06351) caught 28% of the severe outages in the riskiest 10% of changes. The other 72% came from changes that looked safer. So a prediction can raise a level and never prove that a change is safe.
- A large study by [Kamei and others](https://sail.cs.queensu.ca/data/pdfs/TSE_ALarge-ScaleEmpiricalStudyOfJust-in-TimeQualityAssurance.pdf) links risk in open source projects to the number of files and to recently changed code. In commercial projects size mattered too, so the size limits stay.
- At a bank, a [fixed set of rules](https://arxiv.org/abs/2604.13462) told risky changes apart barely better than chance, and models trained on the bank's own history did somewhat better. Rules need measuring, and later help from history.
- The US agency CISA rates vulnerabilities with a [decision table](https://www.cisa.gov/sites/default/files/publications/cisa-ssvc-guide%20508c.pdf) instead of one number.

These are other companies' systems. The limits above are our starting values, not proven ones.

**Parked idea** — With enough recorded misses, train a small model on the project's own history. It may only raise the chance.

## Trust the rules

- Keep a set of example changes with their expected levels, also dangerous one-line changes. A dangerous example that comes out lower than expected fails the build. One that comes out higher is reported.
- Before the operator publishes new rules, replay the project's past changes and show which would have changed level, with those that drop first.
- When a low or medium change is reverted or causes damage, record it as a miss and add it to the examples.
- Show a person one in ten of the low and medium changes that continued without a review, picked at random. This finds misses that nobody would notice otherwise.
- Report misses, and how often a person approved a high change without any edit. The first shows rules that are too weak, the second rules that are too strict.

In v0.1 escalation means pause and notify the [local operator](../../../docs/adr/0012-local-operator.md) in the review inbox. Show reasons and the next permitted action. No external paging or timeout approval.

[Risk ADR](../../../docs/adr/0011-risk-classification.md) · Use the pinned [check and artifact contract](../define-checks-and-artifacts/design.md) for all evidence.
