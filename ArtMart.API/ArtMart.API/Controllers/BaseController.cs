using ArtMart.Application.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtMart.API.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException(AppConstants.ErrorMessages.UserIdNotFound);
            
            return userId;
        }

        protected string GetCurrentUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value 
                ?? throw new UnauthorizedAccessException("User email not found in token");
        }

        protected string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value 
                ?? throw new UnauthorizedAccessException("User role not found in token");
        }

        protected BadRequestObjectResult CreateErrorResponse(string message)
        {
            return BadRequest(new { Message = message });
        }

        protected OkObjectResult CreateSuccessResponse<T>(T data, string message = "Success")
        {
            return Ok(new { Data = data, Message = message, Success = true });
        }
    }
}