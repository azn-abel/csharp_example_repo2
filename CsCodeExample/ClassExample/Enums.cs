using System.ComponentModel;
using System.Reflection;

namespace CsCodeExample;

/// <summary>
/// Represents the gender of an individual.
/// </summary>
public enum Gender
{
    /// <summary>
    /// Represents a neutral gender.
    /// </summary>
    Neutrum = 0,

    /// <summary>
    /// Represents a masculine gender.
    /// </summary>
    Masculinum = 1,

    /// <summary>
    /// Represents a feminine gender.
    /// </summary>
    Femininum = 2
}

/// <summary>
/// Represents the sex of an individual.
/// </summary>
public enum Sex
{
    /// <summary>
    /// Represents the male sex.
    /// </summary>
    [Description("Male desc")] // Attributes
    Male = 0,

    /// <summary>
    /// Represents the female sex.
    /// </summary>
    [Description("Female desc")]
    Female = 1
}

/// <summary>
/// Provides extension methods for enumerations.
/// </summary>
public static class EnumEx
{
    /// <summary>
    /// Gets the description attribute of an enumeration value.
    /// </summary>
    /// <param name="value">The enumeration value to get the description for.</param>
    /// <returns>
    /// The description of the enumeration value if it has a description attribute; otherwise, the name of the enumeration value.
    /// </returns>
    public static String GetDescription(this Enum value)
    {
        FieldInfo field = value.GetType().GetField(value.ToString()); // Reflection
        DescriptionAttribute attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
        return attribute == null ? value.ToString() : attribute.Description;
    }
}