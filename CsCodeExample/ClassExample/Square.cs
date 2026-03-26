namespace CsCodeExample;

/// <summary>
/// Represents a geometric shape.
/// </summary>
abstract class Shape // keyword: abstract
{
    /// <summary>
    /// Calculates the area of the shape.
    /// </summary>
    /// <returns>The area of the shape as a double.</returns>
    public abstract double CalcArea();
}

/// <summary>
/// Represents a square shape.
/// </summary>
class Square : Shape
{
    /// <summary>
    /// The length of the side of the square.
    /// </summary>
    protected double side; // AccessModifier: protected

    /// <summary>
    /// Initializes a new instance of the <see cref="Square"/> class with the specified side length.
    /// </summary>
    /// <param name="side">The length of the side of the square.</param>
    public Square(double side)
    {
        this.side = side; // keyword: this (to distinct field from local variable when they have same name)
    }

    /// <summary>
    /// Calculates the area of the square.
    /// </summary>
    /// <returns>The area of the square as a double.</returns>
    public override double CalcArea()
    {
        return side * side;
    }
}