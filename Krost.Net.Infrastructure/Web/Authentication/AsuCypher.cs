using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Crypto.Parameters;
using System.Security.Cryptography;
using System.Text;

namespace Krost.Net.Infrastructure.Web.Authentication
{
    // Немного переписанный (под .net core) код из ASUWeb.Core.Utilities.StringCipher
    internal static class AsuCypher
    {
        private const int Keysize = 256;
        private const int DerivationIterations = 1000;

        private const string krostPassPhrase = "280263";

        internal static string Decrypt(string cipherText)
        {
            // Get the complete stream of bytes that represent:
            // [32 bytes of Salt] + [32 bytes of IV] + [n bytes of CipherText]
            var cipherTextBytesWithSaltAndIv = Convert.FromBase64String(cipherText);
            // Get the saltbytes by extracting the first 32 bytes from the supplied cipherText bytes.
            var saltStringBytes = cipherTextBytesWithSaltAndIv.Take(Keysize / 8).ToArray();
            // Get the IV bytes by extracting the next 32 bytes from the supplied cipherText bytes.
            var ivStringBytes = cipherTextBytesWithSaltAndIv.Skip(Keysize / 8).Take(Keysize / 8).ToArray();
            // Get the actual cipher text bytes by removing the first 64 bytes from the cipherText string.
            var cipherTextBytes = cipherTextBytesWithSaltAndIv.Skip(Keysize / 8 * 2).Take(cipherTextBytesWithSaltAndIv.Length - Keysize / 8 * 2).ToArray();

            using var password = new Rfc2898DeriveBytes(krostPassPhrase, saltStringBytes, DerivationIterations, HashAlgorithmName.SHA1);
            var keyBytes = password.GetBytes(Keysize / 8);

            var engine = new RijndaelEngine(256);

            var blockSypher = new CbcBlockCipher(engine);
            var cypher = new PaddedBufferedBlockCipher(blockSypher, new Pkcs7Padding());
            var keyParam = new KeyParameter(keyBytes);
            var keyParamWithIV = new ParametersWithIV(keyParam, ivStringBytes);

            cypher.Init(false, keyParamWithIV);

            var decryptedBytes = cypher.DoFinal(cipherTextBytes);

            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}
