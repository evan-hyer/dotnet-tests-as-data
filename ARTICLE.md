# Who decides what happens at minute 240?

A customer pays $50 a month for an LTE connection. The service desk confirms a four-hour interruption. One agent quotes $5 and another quotes $12.50. Both read the same ticket. They disagree about whether “after four hours” includes the fourth hour itself.

That disagreement is a useful place to start an acceptance test. In [Tests as data](https://martinfowler.com/articles/tests-as-data.html), Matteo Vaccari describes separating the behavior people care about from the machinery that verifies it. Relay applies that idea to a fictional credit policy.

## Put the disagreement in the review

Open [the contract](examples/credits.csv). These two cases hold the fee and maintenance flag constant.

| Outage | Credit | Reason |
| --- | ---: | --- |
| 239 minutes | $5.00 | standard |
| 240 minutes | $12.50 | extended |

A billing lead can review the $7.50 difference without knowing C#. The second row states a decision that a vague ticket left open. These examples are proposed policy. A real rollout needs approval from the people responsible for credits.

## Watch a plausible mistake fail

Start the server and run Checks using the [README](README.md). Stop the server, change the extended threshold in Web/Program.cs from `>= 240` to `> 240`, restart and rerun Checks. One expected diagnostic is

    four-hours: expected (200, extended, 1250), got (200, standard, 500)

Restore the inclusive comparison and rerun. The console application references no web project. It submits each row as JSON and compares HTTP status, reason and cents. This catches a wrong response even when the endpoint returns 200. It leaves the implementation free to move into another class or service.

## Protect the decision

Ask a coding assistant to change the implementation while leaving examples, runner and workflow untouched. Review changes to those three areas separately. Require an independent reviewer through branch rules on a real team. A prompt alone cannot enforce that separation.

For a policy change, first agree on the new rows with support. Run them against the old code and inspect which fail. Then change the implementation. Never populate expected amounts by recording what the current API returns.

## Know what the table misses

At exactly $20, the customer receives the same amount as someone whose larger credit was reduced. The reason matters to the agent, so the examples check it too. The table still cannot show whether the browser displays stale results. Calculate a quote, edit the fee and check that the previous quote clears. Keep that interaction test separate from the pricing examples.
