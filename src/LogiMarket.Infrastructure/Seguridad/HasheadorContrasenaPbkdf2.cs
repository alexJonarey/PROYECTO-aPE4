// ROL: adaptador del puerto IHasheadorContrasena. PBKDF2-SHA256 con sal aleatoria por contraseña;
// comparación en tiempo constante. Formato: pbkdf2$iteraciones$salBase64$hashBase64.
using System.Security.Cryptography;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Seguridad;

public sealed class HasheadorContrasenaPbkdf2 : IHasheadorContrasena
{
    private const int Iteraciones = 100_000;

    public string Hashear(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string contrasena, string hash)
    {
        var partes = hash.Split('$');
        if (partes.Length != 4 || partes[0] != "pbkdf2") return false;
        var sal = Convert.FromBase64String(partes[2]);
        var esperado = Convert.FromBase64String(partes[3]);
        var calculado = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, int.Parse(partes[1]), HashAlgorithmName.SHA256, esperado.Length);
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
