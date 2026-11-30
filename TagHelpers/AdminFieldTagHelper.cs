using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PortfolioMvc.TagHelpers;

[HtmlTargetElement("admin-field")]
public sealed class AdminFieldTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        var classes = output.Attributes["class"]?.Value?.ToString();
        output.Attributes.SetAttribute("class", $"compact-field sp-field {classes}".TrimEnd());
    }
}

[HtmlTargetElement("input", Attributes = "admin-control")]
[HtmlTargetElement("select", Attributes = "admin-control")]
[HtmlTargetElement("textarea", Attributes = "admin-control")]
public sealed class AdminControlTagHelper : TagHelper
{
    public override int Order => int.MaxValue;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("admin-control");
        var type = output.Attributes["type"]?.Value?.ToString();
        var css = type == "checkbox" ? "form-check-input"
            : output.TagName == "select" ? "form-select" : "form-control";
        var classes = output.Attributes["class"]?.Value?.ToString();
        output.Attributes.SetAttribute("class", $"{css} {classes}".TrimEnd());

        if (type == "checkbox" || output.Attributes.ContainsName("readonly"))
            return;

        output.Attributes.SetAttribute("data-inline-validation", "");
        if (output.Attributes["id"]?.Value?.ToString() is not { Length: > 0 } id)
            return;

        var validationId = id + "-validation";
        var describedBy = output.Attributes["aria-describedby"]?.Value?.ToString();
        output.Attributes.SetAttribute("aria-describedby", $"{describedBy} {validationId}".TrimStart());
        var message = new TagBuilder("span");
        message.Attributes["id"] = validationId;
        message.Attributes["data-validation-message"] = "";
        message.Attributes["aria-live"] = "polite";
        message.AddCssClass("field-validation-error");
        output.PostElement.AppendHtml(message);
    }
}
