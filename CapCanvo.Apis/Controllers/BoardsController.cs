using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CapCanvo.Core.DTOs;
using CapCanvo.Core.Enums;
using CapCanvo.Core.Interfaces;

namespace CapCanvo.API.Controllers
{
    [ApiController]
    [Route("api/boards")]
    [Authorize]
    public class BoardsController(IBoardService boardService, IUserService userService) : ControllerBase
    {
        private readonly IBoardService _boardService = boardService;
        private readonly IUserService _userService = userService;

        [HttpPost]
        public async Task<IActionResult> CreateBoard([FromBody] CreateBoardRequest request)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var result = await _boardService.CreateBoardAsync(user.Id, user.DisplayName, request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBoards([FromQuery] BoardType? type = null)
        {
            var user = await _userService.GetCurrentUser(User);
            if (user is null || string.IsNullOrEmpty(user.Id))
                return Unauthorized();

            var result = await _boardService.GetMyBoardsAsync(user.Id, type);
            return Ok(result);
        }

        [HttpGet("public")]
        public async Task<IActionResult> GetPublicBoards()
        {
            var user = await _userService.GetCurrentUser(User);
            if (user is null || string.IsNullOrEmpty(user.Id))
                return Unauthorized();

            var result = await _boardService.GetPublicBoardsAsync(user.Id);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBoard(string id)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var board = await _boardService.GetBoard(id, user.Id);
                return Ok(board);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/type")]
        public async Task<IActionResult> UpdateBoardType(string id, [FromBody] UpdateBoardTypeRequest request)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var board = await _boardService.UpdateBoardTypeAsync(id, user.Id, request.Type);
                return Ok(board);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpPost("{id}/regenerate-code")]
        public async Task<IActionResult> RegenerateShareCode(string id)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var newCode = await _boardService.RegenerateShareCodeAsync(id, user.Id);
                return Ok(new { shareToken = newCode });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpPost("join")]
        public async Task<IActionResult> JoinBoard([FromBody] JoinBoardRequest request)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var board = await _boardService.JoinBoardByTokenAsync(request.ShareToken, user);
                return Ok(board);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/members")]
        public async Task<IActionResult> GetMembers(string id)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var members = await _boardService.GetBoardMembersAsync(id, user.Id);
                return Ok(members);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpPost("{id}/members")]
        public async Task<IActionResult> AddMember(string id, [FromBody] AddBoardMemberRequest request)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var member = await _boardService.AddMemberByEmailAsync(id, user.Id, request);
                return Ok(member);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/members/{memberUserId}/role")]
        public async Task<IActionResult> UpdateMemberRole(string id, string memberUserId, [FromBody] UpdateMemberRoleRequest request)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                var updated = await _boardService.UpdateMemberRoleAsync(id, memberUserId, user.Id, request.Role);
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpDelete("{id}/members/{memberUserId}")]
        public async Task<IActionResult> RemoveMember(string id, string memberUserId)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null || string.IsNullOrEmpty(user.Id))
                    return Unauthorized();

                await _boardService.RemoveMemberAsync(id, memberUserId, user.Id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }
    }
}