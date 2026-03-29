namespace CsCodeExample;

/// <summary>
/// Represents an employee with properties related to their salary and company information.
/// </summary>
public interface Employee
{
    /// <summary>
    /// Gets or sets the salary of the employee.
    /// </summary>
    decimal Sallary { get; set; }

    /// <summary>
    /// Gets or sets the company where the employee works.
    /// </summary>
    string Company { get; set; }

    /// <summary>
    /// Gets or sets the number of years the employee has worked.
    /// </summary>
    int YearsOfService { get; set; }

    /// <summary>
    /// Calculates the salary coefficient based on years of service.
    /// </summary>
    /// <returns>A decimal representing the salary coefficient.</returns>
    decimal CalculateSallaryCoeficiente();
}

/// <summary>
/// Represents a user in the system, inheriting from Person and implementing the Employee interface.
/// </summary>
public class User : Person, Employee // Inheritance Class (Parent - Child), Implements Interface
{
    /// <summary>
    /// Gets or sets the username of the user.
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// Gets or sets the email address of the user.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the password of the user. This property is protected.
    /// </summary>
    protected string Password { get; set; }

    /// <summary>
    /// Gets or sets the company where the user works.
    /// </summary>
    public string Company { get; set; }

    /// <summary>
    /// Gets or sets the number of years the user has worked.
    /// </summary>
    public int YearsOfService { get; set; }

    /// <summary>
    /// Gets or sets the salary of the user.
    /// </summary>
    public decimal Sallary { get; set; }

    /// <summary>
    /// Resets the user's password.
    /// </summary>
    /// <param name="pass">The new password to set.</param>
    /// <exception cref="Exception">Thrown when the password is less than 8 characters.</exception>
    public void ResetPassword(string pass)
    {
        if (pass.Length < 8)
            throw new Exception("Password must have at least 8 characters.");
        Password = pass;
    }

    /// <summary>
    /// Returns a string representation of the user, including their company information.
    /// </summary>
    /// <returns>A string that represents the user.</returns>
    public override string ToString()
    {
        return String.Format("{0} ({1})", base.ToString(), Company);
    }

    /// <summary>
    /// Calculates the salary coefficient based on the number of years of service.
    /// </summary>
    /// <returns>A decimal representing the salary coefficient.</returns>
    public decimal CalculateSallaryCoeficiente()
    {
        if (YearsOfService < 10)
            return 1;
        else
            return 1.5m;
    }
}