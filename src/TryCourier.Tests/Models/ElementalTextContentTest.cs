using System.Text.Json;
using TryCourier.Core;
using TryCourier.Exceptions;
using TryCourier.Models;

namespace TryCourier.Tests.Models;

public class ElementalTextContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,
            AltText = "alt_text",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Content = "content",
            DisableTracking = true,
            FontSize = "font_size",
            Highlight = "highlight",
            Href = "href",
            Italic = true,
            Src = "src",
            Strikethrough = true,
            Underline = true,
            Width = "width",
        };

        ApiEnum<string, ElementalTextContentType> expectedType = ElementalTextContentType.String;
        string expectedAltText = "alt_text";
        string expectedBackgroundColor = "background_color";
        bool expectedBold = true;
        string expectedColor = "color";
        string expectedContent = "content";
        bool expectedDisableTracking = true;
        string expectedFontSize = "font_size";
        string expectedHighlight = "highlight";
        string expectedHref = "href";
        bool expectedItalic = true;
        string expectedSrc = "src";
        bool expectedStrikethrough = true;
        bool expectedUnderline = true;
        string expectedWidth = "width";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedAltText, model.AltText);
        Assert.Equal(expectedBackgroundColor, model.BackgroundColor);
        Assert.Equal(expectedBold, model.Bold);
        Assert.Equal(expectedColor, model.Color);
        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedDisableTracking, model.DisableTracking);
        Assert.Equal(expectedFontSize, model.FontSize);
        Assert.Equal(expectedHighlight, model.Highlight);
        Assert.Equal(expectedHref, model.Href);
        Assert.Equal(expectedItalic, model.Italic);
        Assert.Equal(expectedSrc, model.Src);
        Assert.Equal(expectedStrikethrough, model.Strikethrough);
        Assert.Equal(expectedUnderline, model.Underline);
        Assert.Equal(expectedWidth, model.Width);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,
            AltText = "alt_text",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Content = "content",
            DisableTracking = true,
            FontSize = "font_size",
            Highlight = "highlight",
            Href = "href",
            Italic = true,
            Src = "src",
            Strikethrough = true,
            Underline = true,
            Width = "width",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalTextContent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,
            AltText = "alt_text",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Content = "content",
            DisableTracking = true,
            FontSize = "font_size",
            Highlight = "highlight",
            Href = "href",
            Italic = true,
            Src = "src",
            Strikethrough = true,
            Underline = true,
            Width = "width",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ElementalTextContent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, ElementalTextContentType> expectedType = ElementalTextContentType.String;
        string expectedAltText = "alt_text";
        string expectedBackgroundColor = "background_color";
        bool expectedBold = true;
        string expectedColor = "color";
        string expectedContent = "content";
        bool expectedDisableTracking = true;
        string expectedFontSize = "font_size";
        string expectedHighlight = "highlight";
        string expectedHref = "href";
        bool expectedItalic = true;
        string expectedSrc = "src";
        bool expectedStrikethrough = true;
        bool expectedUnderline = true;
        string expectedWidth = "width";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedAltText, deserialized.AltText);
        Assert.Equal(expectedBackgroundColor, deserialized.BackgroundColor);
        Assert.Equal(expectedBold, deserialized.Bold);
        Assert.Equal(expectedColor, deserialized.Color);
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedDisableTracking, deserialized.DisableTracking);
        Assert.Equal(expectedFontSize, deserialized.FontSize);
        Assert.Equal(expectedHighlight, deserialized.Highlight);
        Assert.Equal(expectedHref, deserialized.Href);
        Assert.Equal(expectedItalic, deserialized.Italic);
        Assert.Equal(expectedSrc, deserialized.Src);
        Assert.Equal(expectedStrikethrough, deserialized.Strikethrough);
        Assert.Equal(expectedUnderline, deserialized.Underline);
        Assert.Equal(expectedWidth, deserialized.Width);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,
            AltText = "alt_text",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Content = "content",
            DisableTracking = true,
            FontSize = "font_size",
            Highlight = "highlight",
            Href = "href",
            Italic = true,
            Src = "src",
            Strikethrough = true,
            Underline = true,
            Width = "width",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ElementalTextContent { Type = ElementalTextContentType.String };

        Assert.Null(model.AltText);
        Assert.False(model.RawData.ContainsKey("alt_text"));
        Assert.Null(model.BackgroundColor);
        Assert.False(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.Bold);
        Assert.False(model.RawData.ContainsKey("bold"));
        Assert.Null(model.Color);
        Assert.False(model.RawData.ContainsKey("color"));
        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.DisableTracking);
        Assert.False(model.RawData.ContainsKey("disable_tracking"));
        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.Highlight);
        Assert.False(model.RawData.ContainsKey("highlight"));
        Assert.Null(model.Href);
        Assert.False(model.RawData.ContainsKey("href"));
        Assert.Null(model.Italic);
        Assert.False(model.RawData.ContainsKey("italic"));
        Assert.Null(model.Src);
        Assert.False(model.RawData.ContainsKey("src"));
        Assert.Null(model.Strikethrough);
        Assert.False(model.RawData.ContainsKey("strikethrough"));
        Assert.Null(model.Underline);
        Assert.False(model.RawData.ContainsKey("underline"));
        Assert.Null(model.Width);
        Assert.False(model.RawData.ContainsKey("width"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ElementalTextContent { Type = ElementalTextContentType.String };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,

            // Null should be interpreted as omitted for these properties
            AltText = null,
            BackgroundColor = null,
            Bold = null,
            Color = null,
            Content = null,
            DisableTracking = null,
            FontSize = null,
            Highlight = null,
            Href = null,
            Italic = null,
            Src = null,
            Strikethrough = null,
            Underline = null,
            Width = null,
        };

        Assert.Null(model.AltText);
        Assert.False(model.RawData.ContainsKey("alt_text"));
        Assert.Null(model.BackgroundColor);
        Assert.False(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.Bold);
        Assert.False(model.RawData.ContainsKey("bold"));
        Assert.Null(model.Color);
        Assert.False(model.RawData.ContainsKey("color"));
        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.DisableTracking);
        Assert.False(model.RawData.ContainsKey("disable_tracking"));
        Assert.Null(model.FontSize);
        Assert.False(model.RawData.ContainsKey("font_size"));
        Assert.Null(model.Highlight);
        Assert.False(model.RawData.ContainsKey("highlight"));
        Assert.Null(model.Href);
        Assert.False(model.RawData.ContainsKey("href"));
        Assert.Null(model.Italic);
        Assert.False(model.RawData.ContainsKey("italic"));
        Assert.Null(model.Src);
        Assert.False(model.RawData.ContainsKey("src"));
        Assert.Null(model.Strikethrough);
        Assert.False(model.RawData.ContainsKey("strikethrough"));
        Assert.Null(model.Underline);
        Assert.False(model.RawData.ContainsKey("underline"));
        Assert.Null(model.Width);
        Assert.False(model.RawData.ContainsKey("width"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,

            // Null should be interpreted as omitted for these properties
            AltText = null,
            BackgroundColor = null,
            Bold = null,
            Color = null,
            Content = null,
            DisableTracking = null,
            FontSize = null,
            Highlight = null,
            Href = null,
            Italic = null,
            Src = null,
            Strikethrough = null,
            Underline = null,
            Width = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ElementalTextContent
        {
            Type = ElementalTextContentType.String,
            AltText = "alt_text",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Content = "content",
            DisableTracking = true,
            FontSize = "font_size",
            Highlight = "highlight",
            Href = "href",
            Italic = true,
            Src = "src",
            Strikethrough = true,
            Underline = true,
            Width = "width",
        };

        ElementalTextContent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ElementalTextContentTypeTest : TestBase
{
    [Theory]
    [InlineData(ElementalTextContentType.String)]
    [InlineData(ElementalTextContentType.Link)]
    [InlineData(ElementalTextContentType.Img)]
    public void Validation_Works(ElementalTextContentType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ElementalTextContentType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ElementalTextContentType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<CourierInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ElementalTextContentType.String)]
    [InlineData(ElementalTextContentType.Link)]
    [InlineData(ElementalTextContentType.Img)]
    public void SerializationRoundtrip_Works(ElementalTextContentType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ElementalTextContentType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ElementalTextContentType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ElementalTextContentType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ElementalTextContentType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
