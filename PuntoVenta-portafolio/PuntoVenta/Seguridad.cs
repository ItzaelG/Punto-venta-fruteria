using System;
using System.Security.Cryptography;

namespace PuntoVenta
{
    /// <summary>
    /// Cifrado de contraseñas con PBKDF2 (SHA-256). No se guarda la clave en texto
    /// plano: se guarda "iteraciones.salt.hash" y al iniciar sesión se vuelve a
    /// calcular el hash para compararlo.
    /// </summary>
    public static class Seguridad
    {
        private const int Iteraciones = 100_000;
        private const int TamSalt = 16;   // bytes
        private const int TamHash = 32;   // bytes

        /// <summary>Genera el hash que se guarda en la base de datos.</summary>
        public static string GenerarHash(string clave)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(TamSalt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                clave, salt, Iteraciones, HashAlgorithmName.SHA256, TamHash);

            return $"{Iteraciones}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>Verifica una clave contra el hash almacenado.</summary>
        public static bool Verificar(string clave, string hashAlmacenado)
        {
            try
            {
                if (string.IsNullOrEmpty(hashAlmacenado)) return false;

                string[] partes = hashAlmacenado.Split('.');
                if (partes.Length != 3) return false;

                int iteraciones = int.Parse(partes[0]);
                byte[] salt = Convert.FromBase64String(partes[1]);
                byte[] hashEsperado = Convert.FromBase64String(partes[2]);

                byte[] hashReal = Rfc2898DeriveBytes.Pbkdf2(
                    clave, salt, iteraciones, HashAlgorithmName.SHA256, hashEsperado.Length);

                return CryptographicOperations.FixedTimeEquals(hashReal, hashEsperado);
            }
            catch
            {
                return false;
            }
        }
    }
}
