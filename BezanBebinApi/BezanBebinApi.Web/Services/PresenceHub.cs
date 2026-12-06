using AutoMapper;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

public class PresenceHub : Hub
{
    //private static ConcurrentDictionary<string, string> _onlineUsers = new();

    private readonly UserOnlineRepository _userOnlineRepository;
    private readonly IMapper _mapper;
    string userId = "";

    public PresenceHub(UserOnlineRepository userOnlineRepository,
        IMapper mapper)
    {
        _userOnlineRepository = userOnlineRepository;
        _mapper = mapper;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext().Request.Query["userId"].ToString();
        if (!string.IsNullOrEmpty(userId))
        {
            var user = await _userOnlineRepository.FindByCondition(x => x.UserId == userId);
            if (user != null)
            {
                user.CreatedOn = DateTime.Now;
                user.ConnectionId = Context.ConnectionId;
                user.IsOnline = true;
                user.IsActive = true;
                user.IsAvailable = true;
                await _userOnlineRepository.Update(user);
            }
            else
            {
                var userOnline = new UserOnline
                {
                    IsOnline = true,
                    ConnectionId = Context.ConnectionId,
                    UserId = userId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    IsAvailable = true
                };
                await _userOnlineRepository.Create(userOnline);
            }


            await Clients.All.SendAsync("UserOnline", userId);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception exception)
    {
        var user = await _userOnlineRepository.FindByCondition(x => x.ConnectionId == Context.ConnectionId);
        if (user != null)
        {
            await Clients.All.SendAsync("UserOffline", user.UserId);
            try
            {
                user.ModifiedBy = user.UserId;
                user.ModifiedOn = DateTime.Now;
                user.IsOnline = false;
                user.IsActive = false;
                user.IsAvailable = false;
                await _userOnlineRepository.Update(user);
            }
            catch (Exception)
            { }

        }
        await base.OnDisconnectedAsync(exception);
    }
}
