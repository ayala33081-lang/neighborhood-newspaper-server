using Microsoft.AspNetCore.Mvc;

namespace NeighborhoodNewspaper.Api.Extensions;

public static class ControllerBaseExtensions
{
    // כתובת ההורדה של קובץ (GET api/Files/{id}/download). null אם אין קובץ
    public static string? FileDownloadUrl(this ControllerBase controller, int? fileId)
        => fileId == null
            ? null
            : controller.Url.Action("Download", "Files", new { id = fileId }, controller.Request.Scheme);
}