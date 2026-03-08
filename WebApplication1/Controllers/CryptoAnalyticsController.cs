using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CryptoAnalyticsApi.DTOs;
using CryptoAnalyticsApi.Services;

namespace CryptoAnalyticsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CryptoAnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _service;

    public CryptoAnalyticsController(IAnalyticsService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var analytics = await _service.GetAllAsync();
        return Ok(analytics);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var analytics = await _service.GetByIdAsync(id);

        if (analytics == null)
            return NotFound(new { message = "Analytics not found" });

        return Ok(analytics);
    }

    [Authorize]
    [HttpGet("symbol/{symbol}")]
    public async Task<ActionResult> GetBySymbol(string symbol)
    {
        var analytics = await _service.GetBySymbolAsync(symbol);

        if (analytics == null)
            return NotFound(new { message = "Analytics not found" });

        return Ok(analytics);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult> AddAnalytics([FromBody] CreateCryptoAnalyticsDto dto)
    {
        var created = await _service.AddAnalyticsAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize]
    [HttpPost("{id:int}/reports")]
    public async Task<ActionResult> AddReport(int id, [FromBody] CreateAnalyticsReportDto dto)
    {
        var report = await _service.AddReportAsync(id, dto);

        if (report == null)
            return NotFound(new { message = "Analytics not found" });

        return Ok(report);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateAnalytics(int id, [FromBody] UpdateCryptoAnalyticsDto dto)
    {
        var updated = await _service.UpdateAnalyticsAsync(id, dto);

        if (updated == null)
            return NotFound(new { message = "Analytics not found" });

        return Ok(updated);
    }
}