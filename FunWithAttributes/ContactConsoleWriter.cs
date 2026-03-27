using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace FunWithAttributes;

public class ContactConsoleWriter(Contact contact)
{
    //[Obsolete("This will be removed in version2 " , true)]

    private ConsoleColor _color;
    public void Write()
    {
        UseDefaultColor();
        WriteFirstName();
        WriteAge();
    }

    private void UseDefaultColor()
    {
        var deaultColorAttribute = (DefaultColorAttribute?)Attribute.GetCustomAttribute(typeof(Contact), typeof(DefaultColorAttribute));

        if(deaultColorAttribute != null )
            Console.ForegroundColor = deaultColorAttribute.Color;
    }

    private void WriteFirstName()
    {
        //Console.WriteLine(contact.FirstName);
        PropertyInfo firstNameProperty = typeof(Contact).GetProperty(nameof(Contact.FirstName))!;

        var firstNameDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(firstNameProperty, typeof(DisplayAttribute));

        PreserveForegroundColor();
        var sb = new StringBuilder();

        if (firstNameDisplayAttribute != null )
        {
            Console.ForegroundColor = firstNameDisplayAttribute.Color;
            sb.Append(firstNameDisplayAttribute.Label);
        }

        sb.Append(contact.FirstName);

        Console.WriteLine(sb);
        RestoreForegroundColor();

    }

    private void WriteAge()
    {
        OutputExtraInfo();
        OutputDebugInfo();
        Console.WriteLine(contact.AgeInYears);
    }

    [Conditional("DEBUG")]
    private void OutputDebugInfo()
    {
        Console.WriteLine(" ***DEBUG MODE*** ");
    }

    [Conditional("EXTRA")]
    private void OutputExtraInfo()
    {
        Console.WriteLine(" ***EXTRA MODE*** ");
    }

    private void PreserveForegroundColor()
    {
        _color = Console.ForegroundColor;
    }

    private void RestoreForegroundColor()
    {
        Console.ForegroundColor = _color;
    }
}

