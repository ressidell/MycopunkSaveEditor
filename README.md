# MycopunkSaveEditor

A *really* basic save editor for resources.

It was only tested under Linux with dotnet 11 on game version 2.0.7b27636043



## How to use:

Download repo

Extract to a folder

Edit the "profileDir" in the Program.cs to point to the Mycopunk Profiles folder

Edit the assembly reference paths in MycopunkSaveEditor.csproj point to valid game dlls

Open command line in the folder

Execute `dotnet run`





If the execution fails with "Unhandled exception. System.PlatformNotSupportedException: BinaryFormatter serialization and deserialization have been removed", use this command to fix it:
```
dotnet add package System.Runtime.Serialization.Formatters
```
