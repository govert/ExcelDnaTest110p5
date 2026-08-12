# ExcelDnaTest110p5

Minimal Excel-DNA add-in targeting .NET 10 and referencing
`ExcelDna.AddIn` version `1.10.0-preview5`.

## Build

```powershell
dotnet build -c Release
```

After closing all Excel processes, open the packed XLL matching the bitness of
Excel:

- 64-bit Excel: `bin\Release\net10.0-windows\publish\ExcelDnaTest110p5-AddIn64-packed.xll`
- 32-bit Excel: `bin\Release\net10.0-windows\publish\ExcelDnaTest110p5-AddIn-packed.xll`

In Excel, try:

```text
=Dna110Hello("world")
=Dna110Runtime()
```

The runtime function should return a value beginning with `.NET 10`.

The machine needs the Microsoft Windows Desktop Runtime 10 matching Excel's
bitness. Check installed runtimes with:

```powershell
dotnet --list-runtimes
& "${env:ProgramFiles(x86)}\dotnet\dotnet.exe" --list-runtimes
```
