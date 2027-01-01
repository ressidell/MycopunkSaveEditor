# MycopunkSaveEditor

A *really* basic save editor for resources.
It was only tested under Linux with dotnet 11 on game version 2.0.7b27636043

Running it:
```
dotnet MycopunkSaveEditor.dll
```

If the execution fails with "Unhandled exception. System.PlatformNotSupportedException: BinaryFormatter serialization and deserialization have been removed", use this command to fix it:
```
dotnet add package System.Runtime.Serialization.Formatters
```