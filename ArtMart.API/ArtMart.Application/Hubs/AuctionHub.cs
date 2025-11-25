using ArtMart.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ArtMart.Application.Hubs
{
    public class AuctionHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinAuctionGroup(string artworkId)
        {
            if (Guid.TryParse(artworkId, out _))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"auction_{artworkId}");
                await Clients.Caller.SendAsync("JoinedAuction", artworkId);
            }
        }

        public async Task LeaveAuctionGroup(string artworkId)
        {
            if (Guid.TryParse(artworkId, out _))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"auction_{artworkId}");
                await Clients.Caller.SendAsync("LeftAuction", artworkId);
            }
        }

        public async Task SendBidUpdate(string artworkId, decimal bidAmount)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";
            
            var bidUpdate = new BidNotificationDto
            {
                ArtworkId = Guid.Parse(artworkId),
                NewBidAmount = bidAmount,
                BidderName = userName,
                BidTime = DateTime.UtcNow,
                TotalBids = 0
            };

            await Clients.Group($"auction_{artworkId}").SendAsync("NewBidPlaced", bidUpdate);
        }

        public async Task SendOutbidNotification(string userId, OutbidNotificationDto notification)
        {
            await Clients.Group($"user_{userId}").SendAsync("YouWereOutbid", notification);
        }

        public async Task SendLiveBidUpdate(string artworkId, AuctionUpdateDto update)
        {
            await Clients.Group($"auction_{artworkId}").SendAsync("LiveBidUpdate", update);
        }

        public async Task SendAuctionUpdate(string artworkId, bool isActive, decimal? currentBid)
        {
            var update = new AuctionUpdateDto
            {
                ArtworkId = Guid.Parse(artworkId),
                IsActive = isActive,
                CurrentBid = currentBid,
                LastBidTime = DateTime.UtcNow
            };

            await Clients.Group($"auction_{artworkId}").SendAsync("AuctionUpdated", update);
        }

        public async Task SendUserNotification(string message, string type)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                var notification = new UserNotificationDto
                {
                    Message = message,
                    Type = type,
                    Timestamp = DateTime.UtcNow
                };

                await Clients.Group($"user_{userId}").SendAsync("UserNotification", notification);
            }
        }

        public async Task RequestCurrentAuctionState(string artworkId)
        {
            await Clients.Caller.SendAsync("RequestedAuctionState", artworkId);
        }

        public async Task SendAuctionEndedNotification(string artworkId, AuctionEndedDto notification)
        {
            await Clients.Group($"auction_{artworkId}").SendAsync("AuctionEnded", notification);
        }

        public async Task SendAuctionWonNotification(string userId, AuctionWinnerDto notification)
        {
            await Clients.Group($"user_{userId}").SendAsync("AuctionWon", notification);
        }

        public async Task SendTransactionInitiatedNotification(string userId, TransactionInitiatedDto notification)
        {
            await Clients.Group($"user_{userId}").SendAsync("TransactionInitiated", notification);
        }
    }
}