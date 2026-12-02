using SistemaDeCines.Application.DTOs;
using SistemaDeCines.Application.Interfaces;

namespace SistemaDeCines.Infrastructure.Services;

public class CineService : ICineService
{
    public async Task<List<CineDto>> ObtenerTodos()
    {
        return new List<CineDto>();
    }
}