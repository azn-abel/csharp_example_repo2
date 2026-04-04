namespace CsCodeExample
{
    /// <summary>
    /// Represents a physical address.
    /// </summary>
    public class Address
    {
        /// <summary>
        /// Gets or sets the city of the address.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the street of the address.
        /// </summary>
        public string Street { get; set; }

        /// <summary>
        /// Gets or sets the number of the address.
        /// </summary>
        public int Number { get; set; }
    }

    /// <summary>
    /// Represents a human being.
    /// </summary>
    public abstract class Human
    {
        /// <summary>
        /// Gets or sets the birth date of the human.
        /// </summary>
        public DateTime BirthDate { get; set; }
    }

    /// <summary>
    /// Represents a person with a name, sex, and address.
    /// </summary>
    public class Person : Human
    {
        /// <summary>
        /// Gets or sets the first name of the person.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the person.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the sex of the person.
        /// </summary>
        public Sex PersonSex { get; set; }

        /// <summary>
        /// Gets or sets the home address of the person.
        /// </summary>
        public Address HomeAddress { get; set; }

        /// <summary>
        /// Gets the age of the person based on the birth date.
        /// </summary>
        public int Age 
        { 
            get { return DateTime.Now.Year - BirthDate.Year; } 
        }

        /// <summary>
        /// Gets the display name of the person, which is a combination of the first and last name.
        /// </summary>
        public string DisplayName 
        { 
            get { return FirstName + " " + LastName; } 
        }

        /// <summary>
        /// Returns a string that represents the current person.
        /// </summary>
        /// <returns>A string that contains the first and last name of the person.</returns>
        public override string ToString()
        {
            return String.Format("{0} {1}", FirstName, LastName);
        }
    }
}