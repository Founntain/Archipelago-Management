using System.Text.Json.Serialization;

namespace AP.Backend.Api.Tetrio.Models;

public class ZenithRecords
{
    [JsonPropertyName("entries")] public IList<Record> Entries { get; set; }
}