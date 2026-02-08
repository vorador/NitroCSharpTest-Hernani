using Newtonsoft.Json;

namespace NitroCSharpTest.Core;

public class Rectangle
{
    public int Id { get; set; }
    [JsonProperty(PropertyName = "x", Required = Required.Always)]
    public int X { get; set; }
    [JsonProperty(PropertyName = "y", Required = Required.Always)]
    public int Y { get; set; }
    [JsonProperty(PropertyName = "w", Required = Required.Always)]
    public int Width { get; set; }
    [JsonProperty(PropertyName = "h", Required = Required.Always)]
    public int Height { get; set; }
}