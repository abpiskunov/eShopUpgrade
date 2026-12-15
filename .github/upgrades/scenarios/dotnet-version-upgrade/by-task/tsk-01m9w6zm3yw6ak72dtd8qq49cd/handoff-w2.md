# W2 handoff from W1

- Serializing.cs was deleted. Replace `new Serializing().SerializeBinary(brands)` in eShopLegacyMVC/Controllers/WebApi/FilesController.cs:29 (e.g. with JSON).
- WebHelper.UserAgent now reads from an IHttpContextAccessor. At startup call `services.AddHttpContextAccessor()` and `WebHelper.Configure(accessor)` so _Layout.cshtml:45 keeps working.
