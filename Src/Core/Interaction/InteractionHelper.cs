using System;
using Godot;

namespace Astrophobia.Interaction
{
    // 一条已经确定好样式的 HUD 文本（标题 / 描述 / 动作名 / 信息行通用）
    public readonly struct InteractionText
    {
        public enum Size
        {
            Small,
            Normal,
            Large,
        }

        public enum Tone
        {
            Default,
            Good,
            Muted,
            Warning,
        }

        public string Content { get; }   // 纯文本，不含格式标记
        public int FontSize { get; }     // 已解析的像素字号
        public Color FontColor { get; }  // 已解析的颜色

        public InteractionText(
            string content,
            Size size = Size.Normal,
            Tone tone = Tone.Default,
            int? fontSize = null,
            Color? fontColor = null)
        {
            Content = content ?? string.Empty;
            FontSize = fontSize ?? TextStyle.ResolveFontSize(size);
            FontColor = fontColor ?? TextStyle.ResolveFontColor(tone);
        }

        public override string ToString() => Content;
    }

    // 预设样式到最终数值的唯一映射表
    public static class TextStyle
    {
        public const int BaseFontSize = 10;    // HUD 正文基准字号
        public const int SmallFontSize = 5;
        public const int LargeFontSize = 15;

        public static int ResolveFontSize(InteractionText.Size size) => size switch
        {
            InteractionText.Size.Small => SmallFontSize,
            InteractionText.Size.Large => LargeFontSize,
            _                          => BaseFontSize,
        };

        public static Color ResolveFontColor(InteractionText.Tone tone) => tone switch
        {
            InteractionText.Tone.Good    => Colors.LimeGreen,
            InteractionText.Tone.Muted   => Colors.Gray,   // 注意：Godot 的 Gray 是 #BEBEBE
            InteractionText.Tone.Warning => Colors.Yellow,
            _                            => Colors.White,
        };
    }

    public struct InteractionAction
    {
        public InteractionText Name;
        public int Priority;
        public bool Visible;
        public Action? Handler;
    }

    public class InteractionHelper
    {
        public static Label CreatLabel(InteractionText text, Vector2 size)
        {
            Label label = new Label();
            label.CustomMinimumSize = size;
            label.Text = text.Content;
            label.AddThemeColorOverride("font_color",text.FontColor);
            label.AddThemeFontSizeOverride("font_size", text.FontSize);
            return label;
        }
    }
}
