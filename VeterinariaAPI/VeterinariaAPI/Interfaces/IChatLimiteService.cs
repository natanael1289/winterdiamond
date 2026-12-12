using VeterinariaAPI.Services;

namespace VeterinariaAPI.Interfaces;

public interface IChatLimiteService
{
    ChatLimite Intentar(Guid conversacionId);
}
