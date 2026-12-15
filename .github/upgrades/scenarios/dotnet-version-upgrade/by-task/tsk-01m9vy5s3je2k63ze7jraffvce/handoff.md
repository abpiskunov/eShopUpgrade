# Hand-off: Common and Utilities now SDK-style net10.0

For the MVC wave. Task tsk_01M9VY976QF68ZYNXV7QBTMAF4.

1. **WebHelper**: `eShopLegacy.Utilities.WebHelper.UserAgent` now reads a static `IHttpContextAccessor`. At startup call `services.AddHttpContextAccessor()`, then `WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>())`. Until configured, `UserAgent` returns null. `@WebHelper.UserAgent` in `_Layout.cshtml` is unchanged.
2. **BinaryFormatter**: kept per user decision `binaryformatter-replacement` via `System.Runtime.Serialization.Formatters` 10.0.16 (SYSLIB0011/0050 suppressed in `Serializing.cs`). The entry app csproj must set `<EnableUnsafeBinaryFormatterSerialization>true</EnableUnsafeBinaryFormatterSerialization>`. `UnsafeDeserialize` does not exist on .NET Core, so `DeserializeBinary` now calls `Deserialize` (same signature).
3. **EF6**: Common references EntityFramework 6.5.2. `Common/App.config` (`entityFramework` section) is not read on net10; the entry app must configure EF itself (DbConfiguration / connection factory / connection strings).
4. Newtonsoft.Json and log4net are not referenced by these projects; their bumps belong to the MVC wave.
5. `eShopLegacyMVC.sln` will not build until the MVC and Test waves land.
