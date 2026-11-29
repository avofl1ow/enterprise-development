using FoodDelivery.Application.Contracts.Categories;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления категориями блюд.
/// </summary>
/// <param name="categoryService">Сервис управления категориями.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех категорий блюд.
    /// </summary>
    /// <returns>Коллекция категорий.</returns>
    [HttpGet]
    [EndpointSummary("Получить все категории")]
    [EndpointDescription("Возвращает полный список категорий блюд, доступных в сервисе.")]
    [ProducesResponseType<IReadOnlyList<CategoryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll()
    {
        return Ok(await categoryService.GetAllAsync());
    }

    /// <summary>
    /// Возвращает категорию блюда по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>Найденная категория.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить категорию по ID")]
    [EndpointDescription("Возвращает данные категории блюд по её идентификатору.")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> Get(int id)
    {
        return Ok(await categoryService.GetAsync(id));
    }

    /// <summary>
    /// Создаёт новую категорию блюд.
    /// </summary>
    /// <param name="dto">Данные новой категории.</param>
    /// <returns>Созданная категория.</returns>
    [HttpPost]
    [EndpointSummary("Создать категорию")]
    [EndpointDescription("Добавляет новую категорию блюд в базу данных.")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryCreateUpdateDto dto)
    {
        var created = await categoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет существующую категорию блюд.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="dto">Обновлённые данные категории.</param>
    /// <returns>Обновлённая категория.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить категорию")]
    [EndpointDescription("Обновляет название существующей категории блюд по её идентификатору.")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryCreateUpdateDto dto)
    {
        return Ok(await categoryService.UpdateAsync(id, dto));
    }

    /// <summary>
    /// Удаляет категорию блюд по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой категории.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить категорию")]
    [EndpointDescription("Удаляет категорию блюд, если на неё не ссылаются существующие блюда.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await categoryService.DeleteAsync(id);
        return NoContent();
    }
}
