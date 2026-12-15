using System.Data.Entity;
using System.IO;
using System.Net;

namespace eShopLegacyMVC.Models
{
    // STUB:package Microsoft.AspNet.Identity | types: ApplicationUser, ApplicationDbContext | task: tsk_01M9W7CBX69W6E3Z3N7ESGX7XB
    public class ApplicationUser
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        private int? _zipCode = null; 

        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    var req = HttpWebRequest.Create(uri) as HttpWebRequest;
                    req.Method = "GET";
                    req.ServicePoint.Expect100Continue = false;

                    var response = req.GetResponse();
                    var responseStream = response.GetResponseStream();
                    using (var reader = new StreamReader(responseStream))
                    {
                        var zipCode = reader.ReadToEnd();
                        _zipCode = int.Parse(zipCode);
                    }
                }
                return _zipCode;
            }
        }
    }

    // STUB:package Microsoft.AspNet.Identity.EntityFramework | types: IdentityDbContext<ApplicationUser> | task: tsk_01M9W7CBX69W6E3Z3N7ESGX7XB
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(string connectionString)
            : base(connectionString)
        {
        }
    }
}
