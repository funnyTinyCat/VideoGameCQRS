using MediatR;
using VideoGameCQRS.Models;

namespace VideoGameCQRS.Features.Players.GetPlayerById
{
    public record  GetPlayerByIdQuery(int id) : IRequest<Player?>;
    
}
