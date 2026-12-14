using AutoMapper;
using Meetups.Application.DTOs;
using Meetups.Application.Exceptions;
using Meetups.Application.Services.Interfaces;
using Meetups.Domain.Entities;
using Meetups.Domain.Interfaces;

namespace Meetups.Application.Services.Implementations
{
    public class MeetupService : IMeetupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;

        public MeetupService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<OutputMeetupDto>> GetMeetupsAsync(CancellationToken cancellationToken)
        {
            var meetups = await _unitOfWork.Meetups.GetAllAsync(cancellationToken);

            return _mapper.Map<IEnumerable<OutputMeetupDto>>(meetups);
        }

        public async Task<OutputMeetupDto> GetMeetupAsync(Guid id, CancellationToken cancellationToken)
        {
            var meetup = await _unitOfWork.Meetups.GetAsync(meetup => meetup.Id == id, cancellationToken);

            if (meetup == null)
            {
                throw new NotFoundException("Meetup not found.");
            }

            return _mapper.Map<OutputMeetupDto>(meetup);
        }

        public async Task<OutputMeetupDto> CreateMeetupAsync(InputMeetupDto inputMeetupDto, CancellationToken cancellationToken)
        {
            var ownerId = _currentUser.UserId
                ?? throw new UnauthorizedException("User identity is missing.");

            var meetup = _mapper.Map<Meetup>(inputMeetupDto);
            meetup.OwnerId = ownerId;

            await _unitOfWork.Meetups.AddAsync(meetup, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<OutputMeetupDto>(meetup);
        }

        public async Task<OutputMeetupDto> UpdateMeetupAsync(Guid id, InputMeetupDto inputMeetupDto, CancellationToken cancellationToken)
        {
            var meetup = await GetOwnedMeetupAsync(id, cancellationToken);

            meetup.Name = inputMeetupDto.Name;
            meetup.DateAndTime = inputMeetupDto.DateAndTime;
            meetup.Organizer = inputMeetupDto.Organizer;
            meetup.Address = inputMeetupDto.Address;
            meetup.Description = inputMeetupDto.Description;

            _unitOfWork.Meetups.Update(meetup);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<OutputMeetupDto>(meetup);
        }

        public async Task DeleteMeetupAsync(Guid id, CancellationToken cancellationToken)
        {
            var meetup = await GetOwnedMeetupAsync(id, cancellationToken);

            _unitOfWork.Meetups.Remove(meetup);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private async Task<Meetup> GetOwnedMeetupAsync(Guid id, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId
                ?? throw new UnauthorizedException("User identity is missing.");

            var meetup = await _unitOfWork.Meetups.GetAsync(meetup => meetup.Id == id, cancellationToken);

            if (meetup == null)
            {
                throw new NotFoundException("Meetup not found.");
            }

            if (meetup.OwnerId != userId)
            {
                throw new ForbiddenException("Only the creator can modify this meetup.");
            }

            return meetup;
        }
    }
}
