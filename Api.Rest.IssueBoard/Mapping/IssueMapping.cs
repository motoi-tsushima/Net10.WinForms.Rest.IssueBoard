using Api.Rest.IssueBoard.Models;
using Shared.Rest.IssueBoard.Dtos;
using Shared.Rest.IssueBoard.Enums;

namespace Api.Rest.IssueBoard.Mapping;

public static class IssueMapping
{
    public static IssueListItemDto ToListItemDto(this Issue issue) => new()
    {
        Id = issue.Id,
        AuthorName = issue.AuthorName,
        CreatedAt = issue.CreatedAt,
        Category = issue.Category,
        Title = issue.Title,
        Status = (IssueStatus)issue.Status,
        ResolverName = issue.ResolverName,
        ResolvedAt = issue.ResolvedAt
    };

    public static IssueDetailDto ToDetailDto(this Issue issue) => new()
    {
        Id = issue.Id,
        AuthorName = issue.AuthorName,
        CreatedAt = issue.CreatedAt,
        Category = issue.Category,
        Title = issue.Title,
        Description = issue.Description,
        Status = (IssueStatus)issue.Status,
        Resolution = issue.Resolution,
        ResolverName = issue.ResolverName,
        ResolvedAt = issue.ResolvedAt
    };

    public static Issue ToModel(this IssueCreateDto dto) => new()
    {
        AuthorName = dto.AuthorName,
        CreatedAt = DateTime.Now,
        Category = dto.Category,
        Title = dto.Title,
        Description = dto.Description,
        Status = (int)IssueStatus.未着手,
        Resolution = null,
        ResolverName = null,
        ResolvedAt = null
    };

    public static void ApplyUpdate(this Issue issue, IssueUpdateDto dto)
    {
        issue.Category = dto.Category;
        issue.Title = dto.Title;
        issue.Description = dto.Description;
        issue.Status = (int)dto.Status;
        issue.Resolution = dto.Resolution;
        issue.ResolverName = dto.ResolverName;
        issue.ResolvedAt = DateTime.Now;
    }
}
