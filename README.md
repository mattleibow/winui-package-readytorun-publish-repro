# WinUI: package-provided ReadyToRun default breaks publish

A plain WinUI application references a small local package whose
`buildTransitive` props default `PublishReadyToRun` to `true` for Release.
`dotnet publish` performs an implicit restore, but the restore does not see
the package-provided property and the subsequent publish fails.

## Reproduce

On Windows with the .NET SDK 10.0.404 and Windows SDK installed:

```powershell
dotnet pack .\PackageDefaults\PackageDefaults.csproj -o .\packages
dotnet publish .\WinUIRepro\WinUIRepro.csproj
```

The second command fails with `NETSDK1047`: the assets file has no
`net10.0-windows10.0.19041.0/win-x64` target. Supplying only `-r win-x64`
may also fail with `NETSDK1112` on a clean cache because the runtime pack was
not restored; it can succeed if the required pack is already cached.
The same publish succeeds when the restore-relevant property is explicit:

```powershell
dotnet publish .\WinUIRepro\WinUIRepro.csproj -r win-x64 -p:PublishReadyToRun=true
```

Expected: an implicit restore includes the dependencies required to honor the
package's publish setting, or reports a clear unsupported configuration.
The project itself should not need to duplicate a package's build default.

Tested with .NET SDK 10.0.404 and Microsoft.WindowsAppSDK 2.7.0. The NuGet
source is nuget.org's v2 endpoint. On a new SDK installation, setting
`DOTNET_SKIP_WORKLOAD_INTEGRITY_CHECK=true` before the first command prevents
the SDK from repairing unrelated installed workloads.

## Related

[NuGet/Home#11899](https://github.com/NuGet/Home/issues/11899) describes why
command-line restore deliberately excludes package imports, and the resulting
difference from Visual Studio restore. This repro illustrates the effect on
ordinary WinUI publishing; it does not propose enabling arbitrary package
imports during restore.
