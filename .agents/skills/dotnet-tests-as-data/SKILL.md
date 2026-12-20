---
name: dotnet-tests-as-data
description: Build data-driven HTTP tests for ASP.NET Core. Use when adding or reviewing executable business examples, acceptance tables, or regression coverage for a .NET web API.
---

# Turn a business decision into executable examples

Inspect the target repository's instructions, solution, SDK version, endpoint contracts, test projects and CI commands. Reuse its conventions. Pick one observable decision and identify the public entry point. Keep unrelated application behavior unchanged.

## Establish the contract

- Derive expected outcomes from the supplied policy, ticket or approved examples. Flag ambiguous outcomes for review. Never regenerate expected values from current application responses.
- Give each case a stable name. Include a normal case, neighboring values around a threshold, an exclusion that overrides eligibility, and invalid input where relevant. Specify units and rounding. Check reasons or side effects when equal amounts can mask different decisions.
- For example, a store offering free shipping from $50 could use these rows. Replace the schema and values with the target domain.

```csv
case,subtotalCents,localPickup,shippingCents,reason
just-below,4999,false,599,standard
at-threshold,5000,false,0,free
pickup-wins,5000,true,0,pickup
```

## Implement a small runner

Put the table in a versioned test directory. Use the existing integration test host or start the app on a loopback URL and wait for readiness. If adding a console runner, make the fixture path explicit and propagate a nonzero exit on failure.

Use HttpClient to send requests through the public route. Compare the HTTP status before parsing the body. Check named response fields and stable error codes. Keep expected results independent from production classes and calculations. Report case, field, expected and actual without logging secrets.

Build the solution and run the specific integration suite. For a standalone runner, document separate startup and check commands, add them to the existing CI test job where appropriate, and ensure it cleans up its own server. Run from the same working directory locally and in CI.

Reject empty tables, invalid headers, duplicate case names, bad field counts and malformed values. Simple comma splitting works only for unquoted fields without embedded separators or newlines. Use a CSV library or JSON when the domain needs richer values.

## Verify sensitivity

Run the baseline. In an isolated copy, change an inclusive threshold to an exclusive one or alter a single expected value. Confirm the named case fails, discard only that temporary edit and rerun the clean suite. Report what ran, which cases detected the defect, and any missing prerequisites. Document how to add a row. During refactors keep reviewed examples stable and call out changes to the runner or contract separately.
