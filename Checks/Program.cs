using System.Net.Http.Json;
using System.Text.Json;

var rows = File.ReadAllLines("examples/credits.csv");
if (rows.Length < 2 || rows[0] != "case,feeCents,minutes,planned,status,reason,creditCents")
    throw new InvalidDataException("Expected header and at least one case.");

using var client = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5080") };
var names = new HashSet<string>();
var failures = 0;
foreach (var row in rows.Skip(1))
{
    var fields = row.Split(',');
    if (fields.Length != 7 || string.IsNullOrWhiteSpace(fields[0]) || !names.Add(fields[0]))
        throw new InvalidDataException(row);

    var expected = (int.Parse(fields[4]), fields[5], int.Parse(fields[6]));
    if (expected.Item1 != 200 && expected != (400, "invalid", 0))
        throw new InvalidDataException(row);

    using var response = await client.PostAsJsonAsync("/api/credits", new
    {
        feeCents = int.Parse(fields[1]),
        minutes = int.Parse(fields[2]),
        planned = bool.Parse(fields[3])
    });
    var status = (int)response.StatusCode;
    var body = await response.Content.ReadFromJsonAsync<JsonElement>();
    var actual = status == 200
        ? (status, body.GetProperty("reason").GetString(), body.GetProperty("creditCents").GetInt32())
        : (status, body.GetProperty("status").GetInt32() == 400 ? "invalid" : "unexpected", 0);
    if (actual != expected)
    {
        Console.Error.WriteLine($"{fields[0]}: expected {expected}, got {actual}");
        failures++;
    }
}
Console.WriteLine($"{names.Count - failures}/{names.Count} cases passed");
return failures == 0 ? 0 : 1;
