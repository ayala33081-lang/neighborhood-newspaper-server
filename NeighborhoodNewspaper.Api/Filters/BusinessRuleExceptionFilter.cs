using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using NeighborhoodNewspaper.BLL.Services;

namespace NeighborhoodNewspaper.Api.Filters;

public class BusinessRuleExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is BusinessRuleException businessEx)
        {
            context.Result = new BadRequestObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "הפעולה לא אפשרית",
                Detail = businessEx.Message
            });
            context.ExceptionHandled = true;
        }
        else if (context.Exception is DbUpdateException)
        {
            context.Result = new ConflictObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "הפעולה נכשלה",
                Detail = "הרשומה קשורה לנתונים אחרים (למשל היסטוריה, הודעות או קבצים), ולכן אי אפשר לבצע את הפעולה."
            });
            context.ExceptionHandled = true;
        }
    }
}