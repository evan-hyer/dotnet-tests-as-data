# Relay | LTE service credits

A support agent enters a monthly fee and outage duration to estimate a credit. This sample uses a fictional USD policy for a single incident. It never updates a bill.

[Read the walkthrough](ARTICLE.md) · [Review the executable examples](examples/credits.csv)

## Run locally

Install the [.NET 10 LTS SDK](https://dotnet.microsoft.com/download/dotnet/10.0). From the repository root run

    dotnet build Relay.slnx
    dotnet run --project Web --urls http://127.0.0.1:5080

Open http://127.0.0.1:5080 and calculate the default quote. Expect $12.50. In another terminal at the root run

    dotnet run --project Checks

The console app calls the real HTTP endpoint. Expect 14/14 cases passed and exit code zero. Stop the server with Ctrl+C. GitHub Actions runs these steps on pushes and pull requests.

## API

POST /api/credits with Content-Type application/json and the following body.

    {"feeCents":5000,"minutes":240,"planned":false}

Expected HTTP 200 response

    {"reason":"extended","creditCents":1250}

Use integer cents from 1 to 100000 and whole minutes from 0 to 44640. Outside those bounds expect HTTP 400. Planned work receives zero. Unplanned outages pay 0% below 60 minutes, 10% from 60 through 239 and 25% thereafter. Round half cents up, then cap at $20. Only a reduction triggers the capped reason.

The CSV uses simple unquoted fields and unique case names. On rejected requests invalid and 0 are runner labels for a 400 problem response. This sample omits subscriber records, authorization, outage verification and payment processing.

[Explore the Salesforce example](https://github.com/evan-hyer/salesforce-tests-as-data) to see how Service Cloud agents transfer Cases to Tier 2 and keep customer callbacks on their own task lists.

## Reuse the agent skill

Copy the entire [dotnet-tests-as-data](.agents/skills/dotnet-tests-as-data/SKILL.md) folder into `.agents/skills/dotnet-tests-as-data/` in your own repository. Open a new Codex session there and try this prompt.

> Use $dotnet-tests-as-data to test our shipping policy. Standard delivery costs $5.99 below $50 and is free at $50 or more. Local pickup always wins. Check both the amount and reason, show a failing boundary case, then rerun the clean suite.

The skill works independently of Relay. It guides the agent through choosing a test boundary, writing reviewable examples, running them and checking that a deliberate defect is detected.
