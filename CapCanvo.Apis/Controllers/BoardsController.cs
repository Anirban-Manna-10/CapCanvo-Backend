using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CapCanvo.Core.DTOs;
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
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBoards()
        {
            var user = await _userService.GetCurrentUser(User);
            if (user is null || string.IsNullOrEmpty(user.Id))   
                return Unauthorized();

            var result = await _boardService.GetMyBoardsAsync(user.Id);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBoard(string id)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null)
                    return Unauthorized();

                var board = await _boardService.GetBoard(id, user.Id);
                if (board is null)
                    return NotFound();
                    
                return Ok(board);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return Forbid();
            }
        }

        [HttpPost("{id}/regenerate-code")]
        public async Task<IActionResult> RegenerateShareCode(string id)
        {
            try
            {
                var user = await _userService.GetCurrentUser(User);
                if (user is null)
                    return Unauthorized();

                var newCode = await _boardService.RegenerateShareCodeAsync(id, user.Id);
                return Ok(new { shareToken = newCode });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }
    }
}