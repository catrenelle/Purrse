using System.Security.Cryptography;
using System.Text;
using Purrse.Core.Interfaces.Services;

namespace Purrse.Api.Services;

public class EncryptionService : IEncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _legacyKey;

    // Version prefix allows migrating cipher formats without breaking existing data
    private const byte VersionAesGcm = 0x02;

    private const int GcmNonceSize = 12;
    private const int GcmTagSize = 16;
    private const int AesCbcIvSize = 16;

    public EncryptionService(IConfiguration configuration)
    {
        var keyString = configuration["BankSync:EncryptionKey"]
            ?? throw new InvalidOperationException("BankSync:EncryptionKey is not configured");

        // New key: HKDF-derived for AES-GCM
        var inputKey = Encoding.UTF8.GetBytes(keyString);
        _key = HKDF.DeriveKey(HashAlgorithmName.SHA256, inputKey, 32, info: Encoding.UTF8.GetBytes("purrse-encryption-v2"));

        // Legacy key: plain SHA256 for decrypting old AES-CBC data
        _legacyKey = SHA256.HashData(inputKey);
    }

    public string Encrypt(string plainText)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var nonce = RandomNumberGenerator.GetBytes(GcmNonceSize);
        var cipherBytes = new byte[plainBytes.Length];
        var tag = new byte[GcmTagSize];

        using var aesGcm = new AesGcm(_key, GcmTagSize);
        aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tag);

        // Format: [version(1)] [nonce(12)] [tag(16)] [ciphertext]
        var result = new byte[1 + nonce.Length + tag.Length + cipherBytes.Length];
        result[0] = VersionAesGcm;
        Buffer.BlockCopy(nonce, 0, result, 1, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, 1 + nonce.Length, tag.Length);
        Buffer.BlockCopy(cipherBytes, 0, result, 1 + nonce.Length + tag.Length, cipherBytes.Length);

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string cipherText)
    {
        var fullCipher = Convert.FromBase64String(cipherText);

        // Version prefix identifies the cipher format
        if (fullCipher.Length > 0 && fullCipher[0] == VersionAesGcm)
            return DecryptAesGcm(fullCipher);

        // No version prefix = legacy AES-CBC data
        return DecryptLegacyAesCbc(fullCipher);
    }

    private string DecryptAesGcm(byte[] fullCipher)
    {
        var nonce = new byte[GcmNonceSize];
        var tag = new byte[GcmTagSize];
        var cipherBytes = new byte[fullCipher.Length - 1 - GcmNonceSize - GcmTagSize];

        Buffer.BlockCopy(fullCipher, 1, nonce, 0, GcmNonceSize);
        Buffer.BlockCopy(fullCipher, 1 + GcmNonceSize, tag, 0, GcmTagSize);
        Buffer.BlockCopy(fullCipher, 1 + GcmNonceSize + GcmTagSize, cipherBytes, 0, cipherBytes.Length);

        var plainBytes = new byte[cipherBytes.Length];

        using var aesGcm = new AesGcm(_key, GcmTagSize);
        aesGcm.Decrypt(nonce, cipherBytes, tag, plainBytes);

        return Encoding.UTF8.GetString(plainBytes);
    }

    private string DecryptLegacyAesCbc(byte[] fullCipher)
    {
        using var aes = Aes.Create();
        aes.Key = _legacyKey;

        var iv = new byte[AesCbcIvSize];
        var cipher = new byte[fullCipher.Length - iv.Length];
        Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
        Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);

        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }
}
