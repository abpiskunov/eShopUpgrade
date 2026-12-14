using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
#if NETFRAMEWORK
using System.Web;
using System.Web.Hosting;
#endif
using eShopLegacy.Models;
using eShopLegacy.Utilities;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacy.Common.Test
{
    [TestClass]
    public class CatalogItemBehaviorTests
    {
        private static IList<ValidationResult> Validate(object o)
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(o, new ValidationContext(o), results, true);
            return results;
        }

        private static CatalogItem Valid() => new CatalogItem { Name = "Mug", Price = 9.99m };

        [TestMethod]
        public void NewItem_HasDefaultPicture()
        {
            Assert.AreEqual("dummy.png", CatalogItem.DefaultPictureName);
            Assert.AreEqual("dummy.png", new CatalogItem().PictureFileName);
        }

        [TestMethod]
        public void ValidItem_PassesValidation()
        {
            Assert.AreEqual(0, Validate(Valid()).Count);
        }

        [TestMethod]
        public void MissingName_FailsRequired()
        {
            var item = Valid();
            item.Name = null;
            CollectionAssert.Contains(Validate(item).SelectMany(r => r.MemberNames).ToList(), "Name");
        }

        [TestMethod]
        public void Price_RejectsThreeDecimalsAndOutOfRange()
        {
            var item = Valid();
            item.Price = 1.234m;
            Assert.IsTrue(Validate(item).Any(r => r.MemberNames.Contains("Price")));
            item.Price = 1000001m;
            Assert.IsTrue(Validate(item).Any(r => r.MemberNames.Contains("Price")));
            item.Price = -1m;
            Assert.IsTrue(Validate(item).Any(r => r.MemberNames.Contains("Price")));
            item.Price = 1000000m;
            Assert.AreEqual(0, Validate(item).Count);
        }

        [TestMethod]
        public void StockFields_AreRangeLimited()
        {
            foreach (var setter in new Action<CatalogItem, int>[]
            {
                (i, v) => i.AvailableStock = v,
                (i, v) => i.RestockThreshold = v,
                (i, v) => i.MaxStockThreshold = v,
            })
            {
                var item = Valid();
                setter(item, -1);
                Assert.AreEqual(1, Validate(item).Count);
                setter(item, 10000001);
                Assert.AreEqual(1, Validate(item).Count);
                setter(item, 10000000);
                Assert.AreEqual(0, Validate(item).Count);
            }
        }

        [TestMethod]
        public void StockError_UsesCustomMessage()
        {
            var item = Valid();
            item.AvailableStock = -1;
            Assert.AreEqual("The field Stock must be between 0 and 10 million.", Validate(item).Single().ErrorMessage);
        }

        [TestMethod]
        public void BrandTypeAndSessionModels_HoldValues()
        {
            var brand = new CatalogBrand { Id = 2, Brand = "Acme" };
            var type = new CatalogType { Id = 3, Type = "Mug" };
            var item = new CatalogItem { CatalogBrand = brand, CatalogBrandId = 2, CatalogType = type, CatalogTypeId = 3 };
            Assert.AreSame(brand, item.CatalogBrand);
            Assert.AreEqual(3, item.CatalogType.Id);

            var s = new SessionDemoModel();
            Assert.IsNull(s.IntSessionItem);
            Assert.IsNull(s.StringSessionItem);
            s.IntSessionItem = 5;
            s.StringSessionItem = "x";
            Assert.AreEqual(5, s.IntSessionItem);
            Assert.AreEqual("x", s.StringSessionItem);
        }
    }

    [TestClass]
    public class PaginatedItemsViewModelBehaviorTests
    {
        [TestMethod]
        [DataRow(0L, 10, 0)]
        [DataRow(1L, 10, 1)]
        [DataRow(10L, 10, 1)]
        [DataRow(11L, 10, 2)]
        [DataRow(95L, 10, 10)]
        public void TotalPages_IsCeilingOfCountOverPageSize(long count, int pageSize, int expected)
        {
            var vm = new PaginatedItemsViewModel<string>(0, pageSize, count, new string[0]);
            Assert.AreEqual(expected, vm.TotalPages);
        }

        [TestMethod]
        public void Constructor_AssignsProperties()
        {
            var data = new[] { "a", "b" };
            var vm = new PaginatedItemsViewModel<string>(3, 2, 7, data);
            Assert.AreEqual(3, vm.ActualPage);
            Assert.AreEqual(2, vm.ItemsPerPage);
            Assert.AreEqual(7L, vm.TotalItems);
            Assert.AreSame(data, vm.Data);
        }
    }

    [Serializable]
    public class Payload
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }

    [TestClass]
    public class SerializingBehaviorTests
    {
        [TestMethod]
        public void SerializableObject_RoundTrips()
        {
            var s = new Serializing();
            using (var stream = s.SerializeBinary(new Payload { Name = "n", Value = 4 }))
            {
                var result = s.Deserialize<Payload>(stream);
                Assert.AreEqual("n", result.Name);
                Assert.AreEqual(4, result.Value);
            }
        }

        [TestMethod]
        public void SerializedStream_IsAtPositionZeroAndNotEmpty()
        {
            var s = new Serializing();
            using (var stream = s.SerializeBinary(new Payload { Name = "n", Value = 4 }))
            {
                Assert.AreEqual(0L, stream.Position);
                Assert.IsTrue(stream.Length > 0);
            }
        }

        [TestMethod]
        public void BrandListPayload_RoundTrips()
        {
            var s = new Serializing();
            var brands = new List<BrandLike>
            {
                new BrandLike { Id = 1, Brand = "Acme" },
                new BrandLike { Id = 2, Brand = "Contoso" },
            };
            using (var stream = s.SerializeBinary(brands))
            {
                var result = s.Deserialize<List<BrandLike>>(stream);
                Assert.AreEqual(2, result.Count);
                Assert.AreEqual(2, result[1].Id);
                Assert.AreEqual("Contoso", result[1].Brand);
            }
        }

        [TestMethod]
        public void DeserializeBinary_RewindsStreamFirst()
        {
            var s = new Serializing();
            using (var stream = s.SerializeBinary(new Payload { Name = "n", Value = 4 }))
            {
                stream.Seek(0, System.IO.SeekOrigin.End);
                var result = s.Deserialize<Payload>(stream);
                Assert.AreEqual(4, result.Value);
            }
        }
    }

    [Serializable]
    public class BrandLike
    {
        public int Id { get; set; }
        public string Brand { get; set; }
    }

#if NETFRAMEWORK
    [TestClass]
    public class WebHelperBehaviorTests
    {
        private class FakeWorkerRequest : SimpleWorkerRequest
        {
            private readonly string _userAgent;

            public FakeWorkerRequest(string userAgent) : base("/", AppDomain.CurrentDomain.BaseDirectory, "default.aspx", "", new System.IO.StringWriter())
            {
                _userAgent = userAgent;
            }

            public override string GetKnownRequestHeader(int index) =>
                index == HeaderUserAgent ? _userAgent : base.GetKnownRequestHeader(index);
        }

        [TestMethod]
        public void UserAgent_ReadsFromCurrentRequest()
        {
            var previous = HttpContext.Current;
            try
            {
                HttpContext.Current = new HttpContext(new FakeWorkerRequest("UnitTestAgent/1.0"));
                Assert.AreEqual("UnitTestAgent/1.0", WebHelper.UserAgent);
            }
            finally
            {
                HttpContext.Current = previous;
            }
        }
        }
#endif
}

