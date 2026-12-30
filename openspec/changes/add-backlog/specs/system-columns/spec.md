## ADDED Requirements

### Requirement: Tell system columns apart

Every board SHALL show the Backlog first and Closed last, and SHALL distinguish both from workflow columns by icon, word and shape, not only by colour.

#### Scenario: Look at a board

- **WHEN** the operator opens a board with three workflow columns
- **THEN** the Backlog and Closed carry a lock and the word System, and the three columns stand between them under the workflow's name and version

#### Scenario: Without colour

- **WHEN** the board is shown in greyscale or read by a screen reader
- **THEN** each system column is still announced or marked as a system column

#### Scenario: Try to edit one

- **WHEN** the operator tries to rename, move, delete or assign an agent to a system column
- **THEN** nothing changes and the UI explains why

#### Scenario: Scroll a long workflow

- **WHEN** the workflow is wider than the screen
- **THEN** the Backlog stays in view while the workflow columns scroll

### Requirement: Close ended work

A card SHALL move to Closed with its outcome when its run ends.

#### Scenario: Completed and failed

- **WHEN** one run completes and another fails
- **THEN** both cards are in Closed with different outcomes, and neither is counted as active

#### Scenario: Rerun a closed card

- **WHEN** the operator confirms a rerun of a closed card
- **THEN** the card returns to the stage of the new attempt and keeps its earlier history
