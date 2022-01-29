using Microsoft.AspNetCore.Razor.TagHelpers;

namespace MES.Mvc.TagHelpers
{
    public class MongoPaginationTagHelper : TagHelper
    {
        public string PageUrl { get; set; }
        public int CurrentPage { get; set; }
        public int LastPage { get; set; }
        public int PageSize { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.Attributes.Add("class", "pagination-container");
            output.TagMode = TagMode.StartTagAndEndTag;

            int firstButtonNumber = CurrentPage - 5;
            int lastButtonNumber = CurrentPage + 4;

            if (lastButtonNumber > LastPage)
            {
                firstButtonNumber = LastPage - 9;
                lastButtonNumber = LastPage;
            }

            if (firstButtonNumber < 1)
                firstButtonNumber = 1;

            if (CurrentPage < 5)
                for (int x = 1; x <= 5 - CurrentPage; x++)
                {
                    if (lastButtonNumber >= LastPage)
                        break;
                    lastButtonNumber++;
                }

            string startingButtons = "";
            if (LastPage == 1 || CurrentPage == 1)
                startingButtons += "<li class=\"page-item disabled PagedList-skipToFirst\"><a class=\"page-link\">&lt;&lt;</a></li><li class=\"page-item disabled PagedList-skipToPrevious\"><a class=\"page-link\">&lt;</a></li>";
            else
                startingButtons += $"<li class=\"page-item PagedList-skipToFirst\"><a class=\"page-link\" href=\"{PageUrl}?pageNumber=1&pageSize={PageSize}\">&lt;&lt;</a></li><li class=\"page-item PagedList-skipToPrevious\"><a class=\"page-link\" href=\"{PageUrl}?pageNumber={CurrentPage - 1}&pageSize={PageSize}\" rel=\"prev\">&lt;</a></li>";

            for (int x = firstButtonNumber; x < CurrentPage; x++)
                startingButtons += $"<li class=\"page-item\"><a class=\"page-link\" href=\"{PageUrl}?pageNumber={x}&pageSize={PageSize}\">{x}</a></li>";

            string endingButtons = "";
            for (int y = CurrentPage + 1; y <= lastButtonNumber; y++)
                endingButtons += $"<li class=\"page-item\"><a class=\"page-link\" href=\"{PageUrl}?pageNumber={y}&pageSize={PageSize}\">{y}</a></li>";

            if (LastPage == 1 || CurrentPage == LastPage)
                endingButtons += "<li class=\"page-item disabled PagedList-skipToNext\"><a class=\"page-link\">&gt;</a></li><li class=\"page-item disabled PagedList-skipToLast\"><a class=\"page-link\">&gt;&gt;</a></li>";
            else
                endingButtons += $"<li class=\"page-item PagedList-skipToNext\"><a class=\"page-link\" href=\"{PageUrl}?pageNumber={CurrentPage + 1}&pageSize={PageSize}\" rel=\"next\">&gt;</a></li><li class=\"page-item PagedList-skipToLast\"><a class=\"page-link\" href=\"{PageUrl}?pageNumber={LastPage}&pageSize={PageSize}\">&gt;&gt;</a></li>";

            output.Content.SetHtmlContent($"<ul class=\"pagination\">{startingButtons}<li class=\"page-item active\"><span class=\"page-link\">{CurrentPage}</span></li>{endingButtons}</ul>");
        }
    }
}
