using System;
using System.Text.Json.Serialization;
using Polymarket.Net.Enums;

namespace Polymarket.Net.Objects.Models;

/// <summary>
/// Ticker
/// </summary>
public record PolymarketTicker
{
    /// <summary>
    /// ["<c>instrument_id</c>"] Symbol id
    /// </summary>
    [JsonPropertyName("instrument_id")]
    public long SymbolId { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>index_price</c>"] Index price
    /// </summary>
    [JsonPropertyName("index_price")]
    public decimal IndexPrice { get; set; }
    /// <summary>
    /// ["<c>mark_price</c>"] Mark price
    /// </summary>
    [JsonPropertyName("mark_price")]
    public decimal MarkPrice { get; set; }
    /// <summary>
    /// ["<c>last_price</c>"] Last price
    /// </summary>
    [JsonPropertyName("last_price")]
    public decimal LastPrice { get; set; }
    /// <summary>
    /// ["<c>mid_price</c>"] Mid price
    /// </summary>
    [JsonPropertyName("mid_price")]
    public decimal MidPrice { get; set; }
    /// <summary>
    /// ["<c>open_interest</c>"] Open interest
    /// </summary>
    [JsonPropertyName("open_interest")]
    public decimal OpenInterest { get; set; }
    /// <summary>
    /// ["<c>funding_rate</c>"] Funding rate
    /// </summary>
    [JsonPropertyName("funding_rate")]
    public decimal FundingRate { get; set; }
    /// <summary>
    /// ["<c>next_funding</c>"] Next funding
    /// </summary>
    [JsonPropertyName("next_funding")]
    public DateTime NextFunding { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Timestamp
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>long_count</c>"] Number of longs
    /// </summary>
    [JsonPropertyName("long_count")]
    public int? LongCount { get; set; }
    /// <summary>
    /// ["<c>short_count</c>"] Number of shorts
    /// </summary>
    [JsonPropertyName("short_count")]
    public int? ShortCount { get; set; }
    /// <summary>
    /// ["<c>sequence</c>"] Sequence
    /// </summary>
    [JsonPropertyName("sequence")]
    public long? Sequence { get; set; }
    /// <summary>
    /// ["<c>share_unit_version</c>"] Share unit version
    /// </summary>
    [JsonPropertyName("share_unit_version")]
    public int? ShareUnitVersion { get; set; }
    /// <summary>
    /// ["<c>split_phase</c>"] Split phase
    /// </summary>
    [JsonPropertyName("split_phase")]
    public string? SplitPhase { get; set; }
    /// <summary>
    /// ["<c>price_observed_at</c>"] Price observe time
    /// </summary>
    [JsonPropertyName("price_observed_at")]
    public DateTime? PriceObservedAt { get; set; }
    /// <summary>
    /// ["<c>frozen</c>"] Frozen
    /// </summary>
    [JsonPropertyName("frozen")]
    public bool? Frozen { get; set; }
}

