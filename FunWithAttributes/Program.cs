using FunWithAttributes;

Contact sarah = new Contact 
{ 
    FirstName = "Sarah", 
    AgeInYears = 42 
};

var sarahWriter = new ContactConsoleWriter(sarah);

sarahWriter.Write();

Console.WriteLine("\n\nHit enter to exit... ");
Console.ReadLine();

Type type = typeof(Contact);