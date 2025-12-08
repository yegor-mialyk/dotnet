using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text.Encodings.Web;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using My.Common;
using My.Common.DataAnnotations;

namespace My.Web.Common;

public static class HtmlHelpers
{
    private static string GetString(this IHtmlContent content)
    {
        using var writer = new StringWriter();
        content.WriteTo(writer, HtmlEncoder.Default);
        return writer.ToString();
    }

    public static IHtmlContent FieldFor<TModel, TProperty>(this IHtmlHelper<TModel> htmlHelper,
        Expression<Func<TModel, TProperty>> expression,
        object? htmlAttributes = null)
    {
        var expressionProvider = new ModelExpressionProvider(htmlHelper.MetadataProvider);
        var modelExpression = expressionProvider.CreateModelExpression(htmlHelper.ViewData, expression);
        var member = (MemberExpression) expression.Body;
        var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);

        if (modelExpression.Metadata.ModelType != typeof(bool) &&
            !modelExpression.Metadata.ModelType.IsNullableTypeOf<bool>())
            AddCssClass(attributes, "form-control");

        var name = expressionProvider.GetExpressionText(expression);
        var required = member.Member.GetCustomAttributes(typeof(RequiredAttribute), false).FirstOrDefault() != null;

        var label = htmlHelper.DisplayNameFor(expression);
        var validation = htmlHelper.ValidationMessageFor(expression);

        var isCheckBox = false;

        IHtmlContent control;

        if (member.Member.GetCustomAttributes(typeof(DataTypeAttribute), false).FirstOrDefault() is
            DataTypeAttribute {DataType: DataType.Password})
        {
            control = htmlHelper.PasswordFor(expression, attributes);
        }
        else if (member.Member.GetCustomAttributes(typeof(DataTypeAttribute), false).FirstOrDefault() is
            DataTypeAttribute {DataType: DataType.MultilineText})
        {
            attributes.Add("rows", 6);
            control = htmlHelper.TextAreaFor(expression, attributes);
        }
        else if (member.Member.GetCustomAttributes(typeof(DropDownAttribute), false).FirstOrDefault() is
                 DropDownAttribute dropDownAttribute)
        {
            var dicName = dropDownAttribute.Name ?? name + "Dic";

            var items = (htmlHelper.ViewData[dicName]
                         ?? throw new InvalidOperationException($"ViewData['{dicName}'] is null")) as IEnumerable;

            control = htmlHelper.DropDownListFor(expression,
                new SelectList(items, dropDownAttribute.Key, dropDownAttribute.Value), attributes);
        }
        else if (modelExpression.Metadata.ModelType.IsEnum ||
                 modelExpression.Metadata.ModelType.IsNullableEnum())
        {
            control = htmlHelper.DropDownListFor(expression,
                new SelectList(modelExpression.Metadata.ModelType.ToDictionary(), "Key", "Value"), attributes);
        }
        else if (modelExpression.Metadata.ModelType == typeof(bool) ||
                 modelExpression.Metadata.ModelType.IsNullableTypeOf<bool>())
        {
            AddCssClass(attributes, "form-check-input");

            isCheckBox = true;

            var isChecked = bool.TryParse(modelExpression.Model?.ToString(), out var modelChecked) && modelChecked;

            control = htmlHelper.CheckBoxForEx(expression, isChecked, attributes);
        }
        else
            control = htmlHelper.TextBoxForEx(expression, attributes);

        var fieldModel = new FieldModel
        {
            IsCheckBox = isCheckBox,
            Label = label,
            Control = control,
            Validation = validation,
            Id = htmlHelper.IdFor(expression),
            Required = required
        };

#pragma warning disable MVC1000
        return htmlHelper.Partial("_Field", fieldModel);
#pragma warning restore MVC1000
    }

    public static IHtmlContent CheckBoxForEx<TModel, TProperty>(this IHtmlHelper<TModel> htmlHelper,
        Expression<Func<TModel, TProperty>> expression, bool isChecked, object? htmlAttributes = null)
    {
        var name = htmlHelper.IdFor(expression);

        return htmlHelper.CheckBoxEx(name, isChecked, "true", htmlAttributes);
    }

    public static IHtmlContent CheckBoxEx<TModel>(this IHtmlHelper<TModel> _,
        string name, bool? isChecked, string value = "true", object? htmlAttributes = null)
    {
        var tag = new TagBuilder("input");

        tag.Attributes.Add("type", "checkbox");
        tag.Attributes.Add("id", name);
        tag.Attributes.Add("name", name);
        tag.Attributes.Add("value", value);

        if (isChecked.GetValueOrDefault())
            tag.Attributes.Add("checked", "checked");

        tag.MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));

        return tag.RenderSelfClosingTag();
    }

    private static void AddCssClass(IDictionary<string, object> htmlAttributes, string className)
    {
        const string Class = "class";

        htmlAttributes[Class] = htmlAttributes.TryGetValue(Class, out var value) ? $"{value} {className}" : className;
    }

    public static IHtmlContent Submit(this IHtmlHelper _, string buttonText, object? htmlAttributes = null)
    {
        var tag = new TagBuilder("input");

        tag.Attributes.Add("type", "submit");
        tag.Attributes.Add("value", buttonText);

        tag.MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));

        return tag.RenderSelfClosingTag();
    }

    public static IHtmlContent SaveCancel(this IHtmlHelper htmlHelper, [AspMvcAction] string actionName,
        [AspMvcController] string controllerName)
    {
        return new HtmlString($"""
            <div class="mb-3">
                {htmlHelper.Submit("Save", new { @class = "btn btn-primary" }).GetString()}
                <span>&nbsp;</span>
                {htmlHelper.ActionLink("Cancel", actionName, controllerName, null,
                    new { @class = "btn btn-secondary" }).GetString()}
            </div>
            """);
    }

    public static IHtmlContent TextBoxForEx<TModel, TProperty>(
        this IHtmlHelper<TModel> htmlHelper,
        Expression<Func<TModel, TProperty>> expression,
        IDictionary<string, object> htmlAttributes)
    {
        var member = (MemberExpression) expression.Body;

        if (member.Member.GetCustomAttributes(typeof(InputLengthAttribute), false).FirstOrDefault() is
            InputLengthAttribute maxLengthAttribute)
            htmlAttributes.Add("maxlength", maxLengthAttribute.MaximumLength);
        else if (member.Member.GetCustomAttributes(typeof(StringLengthAttribute), false).FirstOrDefault() is
                 StringLengthAttribute stringLengthAttribute)
            htmlAttributes.Add("maxlength", stringLengthAttribute.MaximumLength);

        return htmlHelper.TextBoxFor(expression, htmlAttributes);
    }
}
