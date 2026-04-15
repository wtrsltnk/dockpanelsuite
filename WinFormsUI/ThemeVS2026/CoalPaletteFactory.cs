using System.Drawing;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using WeifenLuo.WinFormsUI.Docking;

namespace WeifenLuo.WinFormsUI.ThemeVS2026
{
    public class CoalPaletteFactory : IPaletteFactory
    {
        private readonly XDocument _xml;

        public CoalPaletteFactory(byte[] file)
        {
            _xml = XDocument.Load(new StreamReader(new MemoryStream(file)));
        }

        public void Initialize(DockPanelColorPalette palette)
        {
            // Extract named colors from Coal.vstheme categories
            Color bg          = ReadColor("ShellInternal", "EnvironmentBackground");                        // #2B2B2B
            Color border      = ReadColor("ShellInternal", "EnvironmentBorder");                            // #3C3C3C
            Color accent      = ReadColor("ShellInternal", "EnvironmentIndicator");                         // #007ACC
            Color uiText      = ReadColor("ShellInternal", "EnvironmentLogo");                              // #CCCCCC
            Color accentDark  = ReadColor("Shell", "AccentFillDefault");                                    // #0E639C
            Color contentText = ReadColor("Text Editor Text Manager Items", "Plain Text", foreground: true);// #F1F1F1

            // Derived tones
            Color bgPanel    = Color.FromArgb(0x25, 0x25, 0x25); // slightly darker for icon areas
            Color bgHover    = Color.FromArgb(0x40, 0x40, 0x40); // between bg and border
            Color bgExtra    = Color.FromArgb(0x4A, 0x4A, 0x4A); // used for grips and extra light states
            Color accentHover = Color.FromArgb(0x1C, 0x97, 0xEA); // lighter accent on hover
            Color textDim    = Color.FromArgb(0x71, 0x71, 0x71); // dimmed text for inactive/disabled

            // AutoHideStrip
            palette.AutoHideStripDefault.Background = bg;
            palette.AutoHideStripDefault.Border     = border;
            palette.AutoHideStripDefault.Text       = uiText;
            palette.AutoHideStripHovered.Background = border;
            palette.AutoHideStripHovered.Border     = accent;
            palette.AutoHideStripHovered.Text       = contentText;

            // Overflow buttons (document well)
            palette.OverflowButtonDefault.Glyph           = uiText;
            palette.OverflowButtonHovered.Background      = border;
            palette.OverflowButtonHovered.Border          = accent;
            palette.OverflowButtonHovered.Glyph           = contentText;
            palette.OverflowButtonPressed.Background      = accent;
            palette.OverflowButtonPressed.Border          = accent;
            palette.OverflowButtonPressed.Glyph           = contentText;

            // Document tabs – selected active
            palette.TabSelectedActive.Background = accent;
            palette.TabSelectedActive.Button     = contentText;
            palette.TabSelectedActive.Text       = contentText;

            // Document tabs – selected inactive (window not focused)
            palette.TabSelectedInactive.Background = border;
            palette.TabSelectedInactive.Button     = uiText;
            palette.TabSelectedInactive.Text       = uiText;

            // Document tabs – unselected
            palette.TabUnselected.Background = bg;
            palette.TabUnselected.Text       = textDim;

            // Document tabs – unselected hovered
            palette.TabUnselectedHovered.Background = border;
            palette.TabUnselectedHovered.Button     = uiText;
            palette.TabUnselectedHovered.Text       = uiText;

            // Tab close buttons – selected active tab
            palette.TabButtonSelectedActiveHovered.Background = accentHover;
            palette.TabButtonSelectedActiveHovered.Border     = accentHover;
            palette.TabButtonSelectedActiveHovered.Glyph      = contentText;
            palette.TabButtonSelectedActivePressed.Background = accentDark;
            palette.TabButtonSelectedActivePressed.Border     = accentDark;
            palette.TabButtonSelectedActivePressed.Glyph      = contentText;

            // Tab close buttons – selected inactive tab
            palette.TabButtonSelectedInactiveHovered.Background = bgExtra;
            palette.TabButtonSelectedInactiveHovered.Border     = bgExtra;
            palette.TabButtonSelectedInactiveHovered.Glyph      = contentText;
            palette.TabButtonSelectedInactivePressed.Background = bgHover;
            palette.TabButtonSelectedInactivePressed.Border     = bgHover;
            palette.TabButtonSelectedInactivePressed.Glyph      = contentText;

            // Tab close buttons – unselected tab (only visible when tab itself is hovered)
            palette.TabButtonUnselectedTabHoveredButtonHovered.Background = bgExtra;
            palette.TabButtonUnselectedTabHoveredButtonHovered.Border     = bgExtra;
            palette.TabButtonUnselectedTabHoveredButtonHovered.Glyph      = uiText;
            palette.TabButtonUnselectedTabHoveredButtonPressed.Background = bgHover;
            palette.TabButtonUnselectedTabHoveredButtonPressed.Border     = bgHover;
            palette.TabButtonUnselectedTabHoveredButtonPressed.Glyph      = contentText;

            // Main window
            palette.MainWindowActive.Background                     = bg;
            palette.MainWindowStatusBarDefault.Background           = accent;
            palette.MainWindowStatusBarDefault.Highlight            = accentHover;
            palette.MainWindowStatusBarDefault.HighlightText        = contentText;
            palette.MainWindowStatusBarDefault.ResizeGrip           = accentDark;
            palette.MainWindowStatusBarDefault.ResizeGripAccent     = accentDark;
            palette.MainWindowStatusBarDefault.Text                 = contentText;

            // Tool window caption – active
            palette.ToolWindowCaptionActive.Background = accent;
            palette.ToolWindowCaptionActive.Button     = contentText;
            palette.ToolWindowCaptionActive.Grip       = accentDark;
            palette.ToolWindowCaptionActive.Text       = contentText;

            // Tool window caption – inactive
            palette.ToolWindowCaptionInactive.Background = border;
            palette.ToolWindowCaptionInactive.Button     = textDim;
            palette.ToolWindowCaptionInactive.Grip       = bgExtra;
            palette.ToolWindowCaptionInactive.Text       = textDim;

            // Tool window caption buttons
            palette.ToolWindowCaptionButtonActiveHovered.Background   = accentHover;
            palette.ToolWindowCaptionButtonActiveHovered.Border       = accentHover;
            palette.ToolWindowCaptionButtonActiveHovered.Glyph        = contentText;
            palette.ToolWindowCaptionButtonPressed.Background         = accentDark;
            palette.ToolWindowCaptionButtonPressed.Border             = accentDark;
            palette.ToolWindowCaptionButtonPressed.Glyph              = contentText;
            palette.ToolWindowCaptionButtonInactiveHovered.Background = bgExtra;
            palette.ToolWindowCaptionButtonInactiveHovered.Border     = bgExtra;
            palette.ToolWindowCaptionButtonInactiveHovered.Glyph      = uiText;

            // Tool window tabs
            palette.ToolWindowTabSelectedActive.Background   = bg;
            palette.ToolWindowTabSelectedActive.Text         = contentText;
            palette.ToolWindowTabSelectedInactive.Background = bg;
            palette.ToolWindowTabSelectedInactive.Text       = uiText;
            palette.ToolWindowTabUnselected.Background       = border;
            palette.ToolWindowTabUnselected.Text             = textDim;
            palette.ToolWindowTabUnselectedHovered.Background = bgHover;
            palette.ToolWindowTabUnselectedHovered.Text       = uiText;
            palette.ToolWindowBorder    = border;
            palette.ToolWindowSeparator = border;

            // Dock target indicator
            palette.DockTarget.Background       = bg;
            palette.DockTarget.Border           = border;
            palette.DockTarget.ButtonBackground = border;
            palette.DockTarget.ButtonBorder     = accent;
            palette.DockTarget.GlyphBackground  = border;
            palette.DockTarget.GlyphArrow       = accent;
            palette.DockTarget.GlyphBorder      = border;

            // Command bar – menu bar
            palette.CommandBarMenuDefault.Background = bg;
            palette.CommandBarMenuDefault.Text       = uiText;

            // Command bar – popup menu default
            palette.CommandBarMenuPopupDefault.Arrow              = uiText;
            palette.CommandBarMenuPopupDefault.BackgroundBottom   = bg;
            palette.CommandBarMenuPopupDefault.BackgroundTop      = bg;
            palette.CommandBarMenuPopupDefault.Border             = border;
            palette.CommandBarMenuPopupDefault.Checkmark          = accent;
            palette.CommandBarMenuPopupDefault.CheckmarkBackground = border;
            palette.CommandBarMenuPopupDefault.IconBackground     = bgPanel;
            palette.CommandBarMenuPopupDefault.Separator          = border;

            // Command bar – popup menu disabled
            palette.CommandBarMenuPopupDisabled.Checkmark          = textDim;
            palette.CommandBarMenuPopupDisabled.CheckmarkBackground = bg;
            palette.CommandBarMenuPopupDisabled.Text               = textDim;

            // Command bar – popup menu hovered
            palette.CommandBarMenuPopupHovered.Arrow              = contentText;
            palette.CommandBarMenuPopupHovered.Checkmark          = accent;
            palette.CommandBarMenuPopupHovered.CheckmarkBackground = border;
            palette.CommandBarMenuPopupHovered.ItemBackground     = border;
            palette.CommandBarMenuPopupHovered.Text               = contentText;

            // Command bar – top-level header hovered
            palette.CommandBarMenuTopLevelHeaderHovered.Background = border;
            palette.CommandBarMenuTopLevelHeaderHovered.Border     = border;
            palette.CommandBarMenuTopLevelHeaderHovered.Text       = contentText;

            // Command bar – toolbar
            palette.CommandBarToolbarDefault.Background             = bg;
            palette.CommandBarToolbarDefault.Border                 = border;
            palette.CommandBarToolbarDefault.Grip                   = bgExtra;
            palette.CommandBarToolbarDefault.OverflowButtonBackground = bg;
            palette.CommandBarToolbarDefault.OverflowButtonGlyph    = uiText;
            palette.CommandBarToolbarDefault.Separator              = border;
            palette.CommandBarToolbarDefault.SeparatorAccent        = bgExtra;
            palette.CommandBarToolbarDefault.Tray                   = bg;

            // Command bar – toolbar button states
            palette.CommandBarToolbarButtonChecked.Background        = border;
            palette.CommandBarToolbarButtonChecked.Border            = accent;
            palette.CommandBarToolbarButtonChecked.Text              = contentText;
            palette.CommandBarToolbarButtonCheckedHovered.Border     = accentHover;
            palette.CommandBarToolbarButtonCheckedHovered.Text       = contentText;
            palette.CommandBarToolbarButtonDefault.Arrow             = uiText;
            palette.CommandBarToolbarButtonHovered.Arrow             = contentText;
            palette.CommandBarToolbarButtonHovered.Separator         = border;
            palette.CommandBarToolbarButtonPressed.Arrow             = contentText;
            palette.CommandBarToolbarButtonPressed.Background        = accentDark;
            palette.CommandBarToolbarButtonPressed.Text              = contentText;
            palette.CommandBarToolbarOverflowHovered.Background      = border;
            palette.CommandBarToolbarOverflowHovered.Glyph           = uiText;
            palette.CommandBarToolbarOverflowPressed.Background      = accent;
            palette.CommandBarToolbarOverflowPressed.Glyph           = contentText;
        }

        // Reads a color from the given category/name in the vstheme XML.
        // Coal.vstheme stores colors as AARRGGBB; the alpha byte is stripped.
        private Color ReadColor(string category, string name, bool foreground = false)
        {
            var source = _xml.Root
                .Element("Theme")
                ?.Elements("Category")
                .FirstOrDefault(c => c.Attribute("Name")?.Value == category)
                ?.Elements("Color")
                .FirstOrDefault(c => c.Attribute("Name")?.Value == name)
                ?.Element(foreground ? "Foreground" : "Background")
                ?.Attribute("Source")?.Value;

            if (source == null)
                return Color.Transparent;

            if (source.Length == 8)
                source = source.Substring(2); // strip alpha byte (AARRGGBB -> RRGGBB)

            return ColorTranslator.FromHtml("#" + source);
        }
    }
}
