using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Web_353501_Slusar.UI.TagHelpers;

[HtmlTargetElement("pager")]
public class PagerTagHelper : TagHelper
{
    private readonly LinkGenerator _linkGenerator;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PagerTagHelper(LinkGenerator linkGenerator, IHttpContextAccessor httpContextAccessor)
    {
        _linkGenerator = linkGenerator;
        _httpContextAccessor = httpContextAccessor;
    }

    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public string? Category { get; set; }
    public bool Admin { get; set; } = false;
    public string Controller { get; set; } = "Product";
    public string Action { get; set; } = "Index";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (TotalPages <= 1)
        {
            output.SuppressOutput();
            return;
        }

        // Создаем контейнер для пейджера
        output.TagName = "nav";
        output.Attributes.SetAttribute("aria-label", "Page navigation");
        
        var ul = new TagBuilder("ul");
        ul.AddCssClass("pagination");
        ul.AddCssClass("justify-content-center");

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            output.SuppressOutput();
            return;
        }

        // Кнопка "Предыдущая"
        var prevLi = new TagBuilder("li");
        prevLi.AddCssClass("page-item");
        if (CurrentPage == 1)
        {
            prevLi.AddCssClass("disabled");
        }
        
        var prevA = new TagBuilder("a");
        prevA.AddCssClass("page-link");
        prevA.Attributes["href"] = "#";
        prevA.Attributes["aria-label"] = "Previous";
        prevA.InnerHtml.AppendHtml("«");
        
        if (CurrentPage > 1)
        {
            var prevPage = CurrentPage - 1;
            var routeValues = new RouteValueDictionary
            {
                { "pageNo", prevPage }
            };
            
            if (!string.IsNullOrEmpty(Category))
            {
                routeValues["category"] = Category;
            }
            
            prevA.Attributes["href"] = _linkGenerator.GetPathByAction(
                Action, 
                Controller, 
                routeValues);
        }
        
        prevLi.InnerHtml.AppendHtml(prevA);
        ul.InnerHtml.AppendHtml(prevLi);

        // Кнопки с номерами страниц
        for (int i = 1; i <= TotalPages; i++)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");
            
            if (i == CurrentPage)
            {
                li.AddCssClass("active");
            }
            
            var a = new TagBuilder("a");
            a.AddCssClass("page-link");
            a.Attributes["href"] = "#";
            a.InnerHtml.Append(i.ToString());
            
            // Генерируем ссылку
            var routeValues = new RouteValueDictionary
            {
                { "pageNo", i }
            };
            
            if (!string.IsNullOrEmpty(Category))
            {
                routeValues["category"] = Category;
            }
            
            a.Attributes["href"] = _linkGenerator.GetPathByAction(
                Action, 
                Controller, 
                routeValues);
            
            li.InnerHtml.AppendHtml(a);
            ul.InnerHtml.AppendHtml(li);
        }

        // Кнопка "Следующая"
        var nextLi = new TagBuilder("li");
        nextLi.AddCssClass("page-item");
        if (CurrentPage == TotalPages)
        {
            nextLi.AddCssClass("disabled");
        }
        
        var nextA = new TagBuilder("a");
        nextA.AddCssClass("page-link");
        nextA.Attributes["href"] = "#";
        nextA.Attributes["aria-label"] = "Next";
        nextA.InnerHtml.AppendHtml("»");
        
        if (CurrentPage < TotalPages)
        {
            var nextPage = CurrentPage + 1;
            var routeValues = new RouteValueDictionary
            {
                { "pageNo", nextPage }
            };
            
            if (!string.IsNullOrEmpty(Category))
            {
                routeValues["category"] = Category;
            }
            
            nextA.Attributes["href"] = _linkGenerator.GetPathByAction(
                Action, 
                Controller, 
                routeValues);
        }
        
        nextLi.InnerHtml.AppendHtml(nextA);
        ul.InnerHtml.AppendHtml(nextLi);

        output.Content.AppendHtml(ul);
    }
}

