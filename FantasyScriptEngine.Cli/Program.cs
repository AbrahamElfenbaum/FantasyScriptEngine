using FantasyScriptEngine.Core;

var scriptWriter = new ScriptRules();
ConsoleKeyInfo key;

//scriptWriter.ConsoleSetup();
while (true)
{
    key = Console.ReadKey(true);
    if (key.Key == ConsoleKey.Escape)
    {
        break;
    }

    //scriptWriter.ProcessKey(key);
}