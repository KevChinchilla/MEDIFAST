using MediFast.API.Models;

namespace MediFast.API.Interfaces;

public interface IJwtService
{
    (string Token, DateTime ExpiraUtc) CrearToken(UsuarioAuthRecord usuario);
}
