## ADDED Requirements

### Requirement: Reproducible local startup

The local stack SHALL start the UI, API and PostgreSQL with one documented command after prerequisites are installed.

#### Scenario: Clean checkout

- **WHEN** a second developer starts a clean checkout
- **THEN** the UI reports that the API is reachable and the API can read and write a database record

#### Scenario: API restart

- **WHEN** the API stops and starts again
- **THEN** the UI shows the outage and recovery and the saved record remains readable

### Requirement: Automated checks

The build SHALL validate changes without deployment or a paid provider.

#### Scenario: A check fails

- **WHEN** a pull request contains a failing test
- **THEN** CI reports the failed check and the build fails

#### Scenario: Main build succeeds

- **WHEN** all checks pass on main
- **THEN** versioned API and web artifacts are available without deployment

### Requirement: One UI build for every environment

The UI SHALL read the API address when it starts and SHALL validate it before use.

#### Scenario: Another environment

- **WHEN** the same build is served with a different valid API address
- **THEN** the UI calls that address without a rebuild

#### Scenario: Invalid address

- **WHEN** the API address is missing or not valid
- **THEN** the UI shows a configuration error and does not call the API
