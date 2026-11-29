using FoodDelivery.Application.Contracts.Dishes;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления блюдами меню.
/// </summary>
/// <param name="dishService">Сервис управления блюдами.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DishesController(IDishService dishService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех блюд.
    /// </summary>
    /// <returns>Коллекция блюд.</returns>
    [HttpGet]
    [EndpointSummary("Получить все блюда")]
    [EndpointDescription("Возвращает полный список блюд меню с их категориями.")]
    [ProducesResponseType<IReadOnlyList<DishDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DishDto>>> GetAll()
    {
        return Ok(await dishService.GetAllAsync());
    }

    /// <summary>
    /// Возвращает блюдо по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <returns>Найденное блюдо.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить блюдо по ID")]
    [EndpointDescription("Возвращает данные блюда и его категории по идентификатору.")]
    [ProducesResponseType<DishDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> Get(int id)
    {
        return Ok(await dishService.GetAsync(id));
    }

    /// <summary>
    /// Создаёт новое блюдо.
    /// </summary>
    /// <param name="dto">Данные нового блюда.</param>
    /// <returns>Созданное блюдо.</returns>
    [HttpPost]
    [EndpointSummary("Создать блюдо")]
    [EndpointDescription("Добавляет новое блюдо в меню с привязкой к существующей категории.")]
    [ProducesResponseType<DishDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> Create([FromBody] DishCreateUpdateDto dto)
    {
        var created = await dishService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего блюда.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Обновлённые данные блюда.</param>
    /// <returns>Обновлённое блюдо.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить блюдо")]
    [EndpointDescription("Обновляет название, вес, цену и категорию существующего блюда.")]
    [ProducesResponseType<DishDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> Update(int id, [FromBody] DishCreateUpdateDto dto)
    {
        return Ok(await dishService.UpdateAsync(id, dto));
    }

    /// <summary>
    /// Удаляет блюдо по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого блюда.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить блюдо")]
    [EndpointDescription("Удаляет блюдо из меню, если оно не используется в существующих заказах.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await dishService.DeleteAsync(id);
        return NoContent();
    }
}
