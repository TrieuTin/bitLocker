using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace BitLock
{
    class CryptoHelper
    {
        private const int SaltSize = 16;
        private const int IvSize = 16;

        public static byte[] GenerateKey(string password, byte[] salt)
        {
            using (var pdb = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                return pdb.GetBytes(32);
            }
        }

        public static void EncryptFile(string inputFile, string outputFile, string password)
        {
            if (string.IsNullOrWhiteSpace(inputFile)) throw new ArgumentNullException(nameof(inputFile));
            if (string.IsNullOrWhiteSpace(outputFile)) throw new ArgumentNullException(nameof(outputFile));
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentNullException(nameof(password));
            if (!File.Exists(inputFile)) throw new FileNotFoundException("Input file not found.", inputFile);

            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var fsOutput = new FileStream(outputFile, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fsOutput.Write(salt, 0, salt.Length);

                using (var aes = Aes.Create())
                {
                    aes.Key = GenerateKey(password, salt);
                    aes.GenerateIV();
                    fsOutput.Write(aes.IV, 0, aes.IV.Length);

                    using (var cs = new CryptoStream(fsOutput, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    using (var fsInput = new FileStream(inputFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        fsInput.CopyTo(cs);
                    }
                }
            }
        }

        public static bool DecryptFile(string inputFile, string outputFile, string password)
        {
            try
            {
                using (var fsInput = new FileStream(inputFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    byte[] salt = new byte[SaltSize];
                    ReadFully(fsInput, salt, 0, salt.Length);

                    byte[] iv = new byte[IvSize];
                    ReadFully(fsInput, iv, 0, iv.Length);

                    using (var aes = Aes.Create())
                    {
                        aes.Key = GenerateKey(password, salt);
                        aes.IV = iv;

                        using (var cs = new CryptoStream(
                            fsInput,
                            aes.CreateDecryptor(),
                            CryptoStreamMode.Read))
                        using (var fsOutput = new FileStream(
                            outputFile,
                            FileMode.Create,
                            FileAccess.Write,
                            FileShare.None))
                        {
                            cs.CopyTo(fsOutput);
                        }
                    }
                }

                return true;
            }
            catch (CryptographicException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        }

        private static void ReadFully(Stream stream, byte[] buffer, int offset, int count)
        {
            while (count > 0)
            {
                int bytesRead = stream.Read(buffer, offset, count);
                if (bytesRead == 0)
                {
                    throw new EndOfStreamException("Unexpected end of stream while reading encrypted data.");
                }

                offset += bytesRead;
                count -= bytesRead;
            }
        }

        public static void LockFolder(string folder, string password)
        {
            string zipPath = folder + ".zip";
            string lockPath = folder + ".lock";

            ZipFile.CreateFromDirectory(folder, zipPath);
            EncryptFile(zipPath, lockPath, password);
            File.Delete(zipPath);
            Directory.Delete(folder, true);
        }

        public static bool UnlockFolder(string lockFile, string password)
        {
            try
            {
                string zipPath = Path.ChangeExtension(lockFile, ".zip");

                bool ok = DecryptFile(lockFile, zipPath, password);

                if (!ok)
                {
                    if (File.Exists(zipPath))
                        File.Delete(zipPath);

                    return false;
                }

                string folderName =
                    Path.GetFileNameWithoutExtension(lockFile);

                string targetFolder =
                    Path.Combine(
                        Path.GetDirectoryName(lockFile),
                        folderName);

                ZipFile.ExtractToDirectory(
                    zipPath,
                    targetFolder);

                // Xóa file tạm zip
                File.Delete(zipPath);

                // Xóa file lock sau khi thành công
                File.Delete(lockFile);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
