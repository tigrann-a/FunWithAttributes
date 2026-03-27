namespace FunWithAttributes;

public class ContactDebugDisplay(Contact contact)
{
    public string UpperName =>
        contact.FirstName.ToUpperInvariant();

    public string AgeInHex =>
        contact.AgeInYears.ToString("X");
}