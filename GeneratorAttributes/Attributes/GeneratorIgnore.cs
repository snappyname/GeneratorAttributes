namespace GeneratorAttributes.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public class GeneratorIgnore : Attribute
{
    public static string ToString()
    {
        return nameof (GeneratorIgnore);
    }
}
