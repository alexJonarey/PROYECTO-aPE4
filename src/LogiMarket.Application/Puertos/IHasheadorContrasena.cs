// ROL: puerto de hashing de contraseñas (nunca se guardan en texto claro).
namespace LogiMarket.Application.Puertos;

public interface IHasheadorContrasena
{
    string Hashear(string contrasena);
    bool Verificar(string contrasena, string hash);
}
