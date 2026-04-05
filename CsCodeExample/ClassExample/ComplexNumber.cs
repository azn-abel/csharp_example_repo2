namespace CsCodeExample;

/// <summary>
/// Represents a complex number and provides methods for complex number arithmetic.
/// </summary>
public class ComplexNumber // class
{
    private double real; // Fields (usually hidden with properties)

    /// <summary>
    /// Gets or sets the real part of the complex number.
    /// </summary>
    public double Real // Properties ( Encapsulation, auto generated - Encapsulate field )
    {
        get { return real; }
        set { real = value; }
    }

    /// <summary>
    /// Gets or sets the imaginary part of the complex number.
    /// </summary>
    public double Imag { get; set; } // Property with hidden field, PascalCase

    /// <summary>
    /// Gets the format string for representing complex numbers.
    /// </summary>
    public static string Format { get { return "a + b * i"; } }

    /// <summary>
    /// Represents the mathematical constant π (pi).
    /// </summary>
    protected const double PI = 3.14; // keyword: const (just for example, in this class Math.PI is used because it has more precision)

    /// <summary>
    /// Initializes a new instance of the <see cref="ComplexNumber"/> class.
    /// </summary>
    public ComplexNumber() { } // class constructor, default - no parameters

    /// <summary>
    /// Initializes a new instance of the <see cref="ComplexNumber"/> class with specified real and imaginary parts.
    /// </summary>
    /// <param name="real">The real part of the complex number.</param>
    /// <param name="imag">The imaginary part of the complex number (default is 0).</param>
    public ComplexNumber(double real, double imag = 0) // constructor with 2 parameters, second has default value 
    {
        Real = real;
        Imag = imag;
    }

    /// <summary>
    /// Adds the specified complex number to the current complex number.
    /// </summary>
    /// <param name="input">The complex number to add.</param>
    /// <returns>A new <see cref="ComplexNumber"/> that is the sum of the two complex numbers.</returns>
    public ComplexNumber Add(ComplexNumber input)
    {
        var result = new ComplexNumber
        {
            Real = Real + input.Real,
            Imag = Imag + input.Imag
        };
        return result;
    }

    /// <summary>
    /// Adds two specified complex numbers.
    /// </summary>
    /// <param name="a">The first complex number.</param>
    /// <param name="b">The second complex number.</param>
    /// <returns>A new <see cref="ComplexNumber"/> that is the sum of the two complex numbers.</returns>
    public static ComplexNumber Add(ComplexNumber a, ComplexNumber b)
    {
        var result = new ComplexNumber
        {
            Real = a.Real + b.Real,
            Imag = b.Imag + b.Imag
        };
        return result;
    }

    /// <summary>
    /// Subtracts the specified complex number from the current complex number.
    /// </summary>
    /// <param name="input">The complex number to subtract.</param>
    /// <returns>A new <see cref="ComplexNumber"/> that is the result of the subtraction.</returns>
    public ComplexNumber Subtract(ComplexNumber input)
    {
        var result = new ComplexNumber
        {
            Real = Real - input.Real,
            Imag = Imag - input.Imag
        };
        return result;
    }

    /// <summary>
    /// Multiplies the specified complex number with the current complex number.
    /// </summary>
    /// <param name="input">The complex number to multiply.</param>
    /// <returns>A new <see cref="ComplexNumber"/> that is the product of the two complex numbers.</returns>
    public ComplexNumber Multiply(ComplexNumber input)
    {
        var result = new ComplexNumber
        {
            Real = Real * input.Real - Imag * input.Imag,
            Imag = Real * input.Imag + Imag * input.Real
        };
        return result;
    }

    /// <summary>
    /// Divides the current complex number by the specified complex number.
    /// </summary>
    /// <param name="input">The complex number to divide by.</param>
    /// <returns>A new <see cref="ComplexNumber"/> that is the result of the division.</returns>
    /// <exception cref="DivideByZeroException">Thrown when attempting to divide by a complex number with both real and imaginary parts equal to zero.</exception>
    public ComplexNumber Divide(ComplexNumber input)
    {
        var result = new ComplexNumber
        {
            Real = (Real * input.Real + Imag * input.Imag) / (input.Real * input.Real + input.Imag * input.Imag),
            Imag = (Real * input.Imag - Imag * input.Real) / (input.Real * input.Real + input.Imag * input.Imag)
        };
        return result;
    }

    /// <summary>
    /// Calculates the modulus (magnitude) of the complex number.
    /// </summary>
    /// <returns>The modulus of the complex number.</returns>
    public double Modul()
    {
        return Math.Sqrt(Real * Real + Imag * Imag);
    }

    /// <summary>
    /// Raises the complex number to the specified power.
    /// </summary>
    /// <param name="n">The exponent to raise the complex number to.</param>
    /// <returns>A new <see cref="ComplexNumber"/> that is the result of raising the complex number to the specified power.</returns>
    public ComplexNumber Pow(int n)
    {
        var result = new ComplexNumber(1, 0);
        if (n != 0)
        {
            for (int i = 0; i < Math.Abs(n); i++)
            {
                result = result.Multiply(this);
            }
            if (n < 0)
            {
                result = new ComplexNumber(1, 0).Divide(result);
            }
        }
        return result;
    }

    /// <summary>
    /// Calculates the n-th roots of the complex number.
    /// </summary>
    /// <param name="n">The degree of the root.</param>
    /// <returns>A list of <see cref="ComplexNumber"/> representing the n-th roots.</returns>
    public List<ComplexNumber> Nroot(int n)
    {
        var result = new List<ComplexNumber>();
        double r = Modul();
        double f = Math.Atan(Imag / Real);
        if (Real == 0.0)
        {
            f = Math.PI / 2;
            if (Imag < 0)
            {
                f += Math.PI;
            }
        }
        if (Real < 0)
        {
            f += Math.PI;
        }
        double p1 = Math.Pow(r, n);

        for (var i = 0; i < n; i++)
        {
            double p2 = (f + 2 * i * Math.PI) / n;
            result.Add(new ComplexNumber(p1 * Math.Cos(p2), p1 * Math.Sin(p2)));
        }
        return result;
    }

    /// <summary>
    /// Returns a string representation of the complex number.
    /// </summary>
    /// <returns>A string that represents the complex number in the format (real, imaginary).</returns>
    public override string ToString() // keyword: override
    {
        return string.Format("({0:0.00}, {1:0.00})", Real, Imag);
    }

    /// <summary>
    /// Returns a CSV (Comma Separated Value) representation of the complex number.
    /// </summary>
    /// <returns>A string in CSV format representing the complex number.</returns>
    public string ToCSV() // CSV - Comma Separated Value
    {
        return string.Format("{0:0.00},{1:0.00}", Real, Imag);
    }

    /// <summary>
    /// Returns a string representation of the complex number in a different format.
    /// </summary>
    /// <returns>A string that represents the complex number in a different format.</returns>
    public virtual string ToDiffString() // keyword: virtual(can be overridden in child class)
    {
        string output = "";
        if (Imag == 0.0)
        {
            output = string.Format("{0}", Real);
        }
        else if (Imag > 0)
        {
            output = string.Format("{0} + {1}i", Real, Imag);
        }
        else if (Imag < 0)
        {
            output = string.Format("{0} - {1}i", Real, -Imag);
        }
        return output;
    }

    /// <summary>
    /// Gets a description of the <see cref="ComplexNumber"/> class.
    /// </summary>
    /// <returns>A string describing the class functionality.</returns>
    public static string GetDescription()
    {
        return "This class implements basic math function with complex numbers.";
    }
}

/// <summary>
/// Represents a more complex number that extends the functionality of <see cref="ComplexNumber"/>.
/// </summary>
public class MoreComplexNumber : ComplexNumber
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MoreComplexNumber"/> class.
    /// </summary>
    public MoreComplexNumber() : base() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="MoreComplexNumber"/> class with specified real and imaginary parts.
    /// </summary>
    /// <param name="real">The real part of the complex number.</param>
    /// <param name="imag">The imaginary part of the complex number (default is 0).</param>
    public MoreComplexNumber(double real, double imag = 0) : base(real, imag) { }

    /// <summary>
    /// Returns a string representation of the more complex number in a different format.
    /// </summary>
    /// <returns>A string that represents the more complex number in a different format.</returns>
    public override string ToDiffString()
    {
        string output = "";
        if (Imag == 0.0)
        {
            output = String.Format("{0}", Real);
        }
        else if (Imag > 0)
        {
            output = String.Format("{0} + {1} * i", Real, Imag);
        }
        else if (Imag < 0)
        {
            output = String.Format("{0} - {1} * i", Real, -Imag);
        }
        return output;
    }
}