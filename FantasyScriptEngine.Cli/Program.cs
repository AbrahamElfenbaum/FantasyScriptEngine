using FantasyScriptEngine.Core;

var scriptWriter = new ScriptWriter();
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