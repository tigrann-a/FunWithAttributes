namespace FunWithAttributes;
using System.Diagnostics;

[DebuggerDisplay("First Name = {FirstName} and Age in Years = {AgeInYears}")]
[DebuggerTypeProxy(typeof(ContactDebugDisplay))]
public class Contact
{
    [Display("First Name: ", ConsoleColor.Green)]
    public required string FirstName { get; set; }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int AgeInYears { get; set; }
}
