# Let users adjust how much runs by itself

## Settings

Add a setting only with the feature that uses it.

| Setting | Scope | Choices | Default | Arrives with |
| --- | --- | --- | --- | --- |
| Review before leaving a stage | Column | Automatic, When needed, Always review | When needed | [Human review](../../../docs/PRODUCT.md#human-review) |
| Risk areas and size limits | Project | Add or raise an area, tighten a limit | [Risk table](../classify-risk/design.md#proposed-defaults) | Risk rules |
| Pull ready cards | Board | Off, On | Off | [Automatic pull](../pull-ready-work/design.md#pull) |
| Work limit | Board | Active runs at once | 1 | Automatic pull |
| Daily budget | Board | Amount | None. Pulling needs one. | Automatic pull |
| Stop after failures | Board | Runs in a row | 3 | Automatic pull |
| When changes overlap | Board | Warn, Wait | Warn | [Card links](../link-cards/design.md#overlap) |
| Import issues | Board | Off, or a repository and label | Off | [Import](../pull-ready-work/design.md#import) |
| Triage new cards | Board | Off, On | Off | [Triage](../pull-ready-work/design.md#triage) |
| Suggest knowledge | Project | Off, On | Off | [Project knowledge](../add-project-knowledge/design.md#suggest-an-entry) |
| Knowledge per assignment | Project | Characters | 8,000 | Project knowledge |
| Chief of staff | Board | Off, or an agent profile and a daily budget | Off | [Chief of staff](../add-chief-of-staff/design.md) |
| Deploy | Environment | Off, Ask, Automatic for low risk | Off | [Deployments](../trigger-deployments/design.md) |
| Wait and daily limit for automatic deployments | Environment | Minutes, number | 10 minutes, 5 a day | [Deployments](../trigger-deployments/design.md) |

## Rules

- Everything that spends money, writes outside OpenSDLC or starts by itself is off until a person turns it on.
- A project sets the outer limit. A board or column can be stricter, never looser. Show where a value comes from.
- No setting switches off a denied path, a failed check, a required approval or the sandbox. Say so on the page instead of hiding it.
- A run keeps the settings it started with. A stricter setting also applies to active runs from their next step, and a looser one only to new runs. Switches for pulling and deploying apply at once.
- Only the authenticated operator changes settings. Agents, triage and imported text cannot. Record the old value, the new value, the time and the operator.
- Before a change that lets more run by itself, show what would now start and ask for confirmation with **Cancel** selected.
- Never put a secret in a setting. A setting may name a [connection](../../../docs/INTEGRATIONS.md#provider-access).

## Ownership

Each module stores and validates its own settings behind its `Contracts`. The page collects them. Add no settings module and no list of untyped keys.
