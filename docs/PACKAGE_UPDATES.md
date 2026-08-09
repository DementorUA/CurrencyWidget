# Package Updates

Pinned package versions were taken from the successfully restored dependency graph on 2026-08-04.

Current direct package pins:

- `Microsoft.WindowsAppSDK` `1.8.260710003`
- `Microsoft.Web.WebView2` `1.0.4129.50`
- `Microsoft.Windows.SDK.BuildTools` `10.0.28000.2526`

To update packages:

1. Change one package version at a time in `CurrencyWidget.WinUI.csproj`.
2. Run `dotnet restore`.
3. Run `dotnet build CurrencyWidget.WinUI.csproj -p:Platform=x64`.
4. Run `scripts/publish.ps1`.
5. Keep the new version only after build and publish both pass.
