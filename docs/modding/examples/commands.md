# Console commands

Subclass `CommandBase` from `Util.Commands` and register it once with `CommandLine.AddCommand` in `OnLoaded`. The command then shows up in the in-game console and in `help`. Whatever `Execute` returns is printed.

Keep the name short and unique, prefix it with your mod if in doubt. A second registration with the same key is rejected with an error in the log.

??? example "A small command"
    ```cs
    using Util.Commands;

    public class MyModCommand : CommandBase
    {
      public override string HelpText => "MyMod tools.";
      public override string[] Arguments => new[] { "status, reset" };
      public override bool IsLaunchCmd => false;
      public override CommandScope Scope => CommandScope.InGame;

      public override string Execute(string[] args)
      {
        if (args.Length == 0)
          return "Usage: mymod status|reset";
        return args[0] switch
        {
          "status" => $"{MyMachine.AllMachines.Count} machines",
          "reset" => Reset(),
          _ => $"Unknown argument {args[0]}"
        };
      }

      private static string Reset()
      {
        MyMachine.ResetAll();
        return "Reset.";
      }
    }
    ```

    ```cs
    CommandLine.AddCommand("mymod", new MyModCommand());
    ```

`Scope` limits where the command may run (`InGame`, `HostOrSinglePlayer`, `CreativeOnly`, ...) and shows up in the help text. `GetCompletions` gives tab completion if you want it.

Commands run on the machine where they are typed. For anything that changes the world, check that you are the server, or send a message to it (see [LaunchPadBooster](../booster.md#network-messages)).
