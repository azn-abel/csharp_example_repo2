namespace CsCodeExample;

/// <summary>
/// Defines an interface for initializing objects with an array of objects.
/// </summary>
public interface InitInterface
{
    /// <summary>
    /// Initializes the implementing object using the provided array of objects.
    /// </summary>
    /// <param name="array">An array of objects used for initialization.</param>
    void Init(object[] array);
}

/// <summary>
/// A generic class that provides functionality to create and manage a list of objects
/// that implement the <see cref="InitInterface"/>.
/// </summary>
/// <typeparam name="T">The type of objects that implement <see cref="InitInterface"/>.</typeparam>
public class GenericTest<T> where T : InitInterface, new()
{
    /// <summary>
    /// Runs the generic test by creating a list of type <typeparamref name="T"/> 
    /// and initializing an instance of <typeparamref name="T"/>.
    /// </summary>
    /// <returns>A list of initialized objects of type <typeparamref name="T"/>.</returns>
    public static List<T> Run()
    {
        List<T> list = new List<T>();
        var t = new T();
        t.Init(new object[2]);
        list.Add(t);
        return list;
    }
}

/// <summary>
/// A class that implements <see cref="InitInterface"/> and provides an integer property.
/// </summary>
public class A : InitInterface
{
    /// <summary>
    /// Gets or sets the integer value for this instance.
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Initializes the instance by setting the property <see cref="X"/> 
    /// using the first element of the provided array.
    /// </summary>
    /// <param name="array">An array of objects used for initialization.</param>
    public void Init(object[] array)
    {
        X = (int)array[0];
    }
}

/// <summary>
/// A class that implements <see cref="InitInterface"/> and provides a double property.
/// </summary>
public class B : InitInterface
{
    /// <summary>
    /// Gets or sets the double value for this instance.
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Initializes the instance by setting the property <see cref="Y"/> 
    /// using the first element of the provided array.
    /// </summary>
    /// <param name="array">An array of objects used for initialization.</param>
    public void Init(object[] array)
    {
        Y = (double)array[0];
    }
}