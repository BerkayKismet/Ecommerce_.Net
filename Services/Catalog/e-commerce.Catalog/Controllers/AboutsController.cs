using ecommerce.Catalog.Dtos.AboutDtos;
using ecommerce.Catalog.Services.AboutServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]

public class AboutsController : ControllerBase
{
    private readonly IAboutService _aboutService; 

    public AboutsController(IAboutService aboutService)
    {
        _aboutService = aboutService;
    }

    [Authorize(Policy = "CatalogReadPermission")]
    [HttpGet]
    public async Task<IActionResult> AboutList()
    {
        var values = await _aboutService.GetAllAboutAsync();
        return Ok(values);
    }

    [Authorize(Policy = "CatalogReadPermission")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAboutById(string id)
    {
        var values = await _aboutService.GetByIdAboutAsync(id);
        return Ok(values);
    }

    [Authorize(Policy = "CatalogFullPermission")]
    [HttpPost]
    public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
    {
        await _aboutService.CreateAboutAsync(createAboutDto);
        return Ok("Hakkımızda Alanı Başarıyla Eklendi.");
    }

    [Authorize(Policy = "CatalogFullPermission")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAbout(string id)
    {
        await _aboutService.DeleteAboutAsync(id);
        return Ok("Hakkımızda Alanı Başarıyla Silindi.");
    }

    [Authorize(Policy = "CatalogFullPermission")]
    [HttpPut]
    public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
    {
        await _aboutService.UpdateAboutAsync(updateAboutDto);
        return Ok("Hakkımızda Alanı Başarıyla Güncellendi.");
    }
}
