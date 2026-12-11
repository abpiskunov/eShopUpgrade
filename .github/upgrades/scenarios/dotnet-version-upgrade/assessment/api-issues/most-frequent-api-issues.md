# Most Frequent API Issues

[← Back to the assessment index](../../assessment.md)

> Detected findings only, not exhaustive: all 9 issues listed come from eShopLegacy.Common and eShopLegacy.Utilities. eShopLegacyMVC and eShopLegacyMVC.Test could only be partially code-analyzed (their observed APIs were all reported compatible), so their System.Web and other API gaps are missing here.

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter | 2 | 22.2% | Source Incompatible |
| T:System.Web.HttpContext | 2 | 22.2% | Source Incompatible |
| M:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter.UnsafeDeserialize(System.IO.Stream,System.Runtime.Remoting.Messaging.HeaderHandler) | 1 | 11.1% | Binary Incompatible |
| P:System.Web.HttpContext.Current | 1 | 11.1% | Source Incompatible |
| P:System.Web.HttpContext.Request | 1 | 11.1% | Source Incompatible |
| P:System.Web.HttpRequest.UserAgent | 1 | 11.1% | Source Incompatible |
| T:System.Web.HttpRequest | 1 | 11.1% | Source Incompatible |

