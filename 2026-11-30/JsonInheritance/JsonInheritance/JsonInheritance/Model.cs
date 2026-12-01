using System.Text.Json.Serialization;

namespace JsonInheritance;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(Auto), "Auto")]
[JsonDerivedType(typeof(Laser), "Laser")]
[JsonDerivedType(typeof(Vliegmachine), "Vliegmachine")]
public class Materiaal
{
    [JsonIgnore] 
    public string Type { get; set; }

    public string StringProp { get; set; }
    public bool BoolProp { get; set; }
    public int IntProp { get; set; }
}

public class Auto : Materiaal
{
    public int VermogenKw { get; set; }
}

public class Laser : Materiaal
{
    public bool IsDodelijk { get; set; }
}

public class Vliegmachine : Materiaal
{
    public string CallSign { get; set; }
}