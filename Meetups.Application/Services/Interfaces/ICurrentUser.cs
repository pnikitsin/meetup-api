namespace Meetups.Application.Services.Interfaces
{
    public interface ICurrentUser
    {
        Guid? UserId { get; }
    }
}
