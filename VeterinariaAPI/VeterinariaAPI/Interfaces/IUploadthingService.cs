namespace VeterinariaAPI.Interfaces;

public interface IUploadthingService
{
    Task<(string Url, string Key)> UploadAsync(
        Stream archivo,
        string nombre,
        string tipo,
        long tamano);
}
