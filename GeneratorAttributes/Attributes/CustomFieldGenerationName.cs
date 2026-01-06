namespace GeneratorAttributes.Attributes;

[AttributeUsage( AttributeTargets.Property)]
public class CustomFieldGenerationName : Attribute
{
    public string Name { get; }
    public CustomFieldGenerationName(string name)
    {
        Name = name;
    }
    
    public static string ToString()
    {
        return nameof (CustomFieldGenerationName);
    }
}
