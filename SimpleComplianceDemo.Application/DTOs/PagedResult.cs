using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Application.DTOs;

/// <summary>
/// Generic paginated result container
/// </summary>
/// <typeparam name="T">The type of items in the result</typeparam>
/// <remarks>
/// This DTO provides pagination metadata along with the items for the current page.
/// It includes navigation information (HasPreviousPage, HasNextPage) to help clients
/// build pagination UI controls.
/// </remarks>
[SwaggerSchema(
    Title = "Paginated Result",
    Description = "Contains paginated items along with pagination metadata (page number, total count, navigation info)")]
public class PagedResult<T>
{
    /// <summary>
    /// The items in the current page
    /// </summary>
    /// <example>[]</example>
    [SwaggerSchema("Items in the current page", Nullable = false)]
    public IEnumerable<T> Items { get; set; } = new List<T>();

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("Current page number (1-based)", Nullable = false)]
    public int PageNumber { get; set; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    /// <example>20</example>
    [SwaggerSchema("Number of items per page", Nullable = false)]
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    /// <example>150</example>
    [SwaggerSchema("Total number of items across all pages", Nullable = false)]
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    /// <example>8</example>
    [SwaggerSchema("Total number of pages (calculated from TotalCount and PageSize)", Nullable = false)]
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>
    /// Whether there is a previous page
    /// </summary>
    /// <example>false</example>
    [SwaggerSchema("Whether there is a previous page (PageNumber > 1)", Nullable = false)]
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Whether there is a next page
    /// </summary>
    /// <example>true</example>
    [SwaggerSchema("Whether there is a next page (PageNumber < TotalPages)", Nullable = false)]
    public bool HasNextPage => PageNumber < TotalPages;
}
