using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Requests.ItSupport.Api.Authentication
{
    public static class ExternalJwtSchemeOptions
    {
        private const string _key = "MIHcAgEBBEIBp5TayUVc7L0tqIYQOyGijyaFYu/l2BLYdFqgoA9LR2ppaJdFiJXo";

        public const string SchemeName = "ServiceDeskJwt";

        public const string Issuer = "krost-sd-issuer";

        public const string Audience = "krost-sd-audience";

        public static SymmetricSecurityKey Key => new(Encoding.ASCII.GetBytes(_key));
    }
}
