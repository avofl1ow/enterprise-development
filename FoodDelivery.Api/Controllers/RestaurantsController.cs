using FoodDelivery.Application.Contracts.Restaurants;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления ресторанами-партнёрами.
/// </summary>
/// <param name="restaurantService">Сервис управления ресторанами.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех ресторанов.
    /// </summary>
    /// <returns>Коллекция ресторанов.</returns>
    [HttpGet]
    [EndpointSummary("Получить все рестораны")]
    [EndpointDescription("Возвращает список всех ресторанов-партнёров службы доставки.")]
    [ProducesResponseType<IReadOnlyList<RestaurantDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RestaurantDto>>> GetAll()
    {
        return Ok(await restaurantService.GetAllAsync());
    }

    /// <summary>
    /// Возвращает ресторан по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <returns>Найденный ресторан.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить ресторан по ID")]
    [EndpointDescription("Возвращает данные ресторана по его идентификатору.")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> Get(int id)
    {
        return Ok(await restaurantService.GetAsync(id));
    }

    /// <summary>
    /// Создаёт новый ресторан.
    /// </summary>
    /// <param name="dto">Данные нового ресторана.</param>
    /// <returns>Созданный ресторан.</returns>
    [HttpPost]
    [EndpointSummary("Создать ресторан")]
    [EndpointDescription("Добавляет нового ресторана-партнёра в базу данных.")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RestaurantDto>> Create([FromBody] RestaurantCreateUpdateDto dto)
    {
        var created = await restaurantService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего ресторана.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="dto">Обновлённые данные ресторана.</param>
    /// <returns>Обновлённый ресторан.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить ресторан")]
    [EndpointDescription("Обновляет название, адрес, рейтинг и часы работы ресторана.")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> Update(int id, [FromBody] RestaurantCreateUpdateDto dto)
    {
        return Ok(await restaurantService.UpdateAsync(id, dto));
    }

    /// <summary>
    /// Удаляет ресторан по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого ресторана.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить ресторан")]
    [EndpointDescription("Удаляет ресторан, если на него не ссылаются существующие заказы.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await restaurantService.DeleteAsync(id);
        return NoContent();
    }
}
