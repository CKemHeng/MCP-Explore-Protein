using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProteinBlog.Backend.DTOs;
using ProteinBlog.Backend.Services;

namespace ProteinBlog.Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CartItemResponse>>> Get()
    {
        return Ok(await _cartService.GetAsync(GetUserId()));
    }

    [HttpPut("items")]
    public async Task<ActionResult<List<CartItemResponse>>> Upsert([FromBody] UpsertCartItemRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        return Ok(await _cartService.UpsertAsync(GetUserId(), request));
    }

    [HttpDelete("items/{productSlug}")]
    public async Task<ActionResult<List<CartItemResponse>>> Remove(string productSlug)
    {
        return Ok(await _cartService.RemoveAsync(GetUserId(), productSlug));
    }

    [HttpPost("sync")]
    public async Task<ActionResult<List<CartItemResponse>>> Sync([FromBody] SyncCartRequest request)
    {
        return Ok(await _cartService.SyncAsync(GetUserId(), request));
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(userId!);
    }
}
