using proyecto_programacion.Models;
using ServiceReference1;

namespace proyecto_programacion.Services
{
    public class DogWcfClientService
    {
        public async Task<DogViewModel> ObtenerPerritoAsync()
        {
            var cliente = new DogServiceClient();

            var respuesta = await cliente.ObtenerPerritoDelDiaAsync();

            await cliente.CloseAsync();

            return new DogViewModel
            {
                ImageUrl = respuesta
            };
        }
    }
}