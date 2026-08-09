# Background Modes

The widget has three background modes: `Transparent`, `Acrylic`, and `Dark`.

WinUI 3 acrylic is implemented through the Windows App SDK `Window.SystemBackdrop`
API. Microsoft documents `DesktopAcrylicBackdrop` as the supported way to show a
live frosted-glass view of desktop content behind a WinUI 3 window.

The `Transparent` overlay mode is intentionally different. In this app, a plain
transparent XAML brush can show an opaque black WinUI backing surface on the
desktop. To preserve the widget's overlay look, `Transparent` uses the older
Win32 layered/accent path that has proven visually stable for this widget.

Current behavior:

- `Transparent` uses a layered window plus transparent accent and a light
  translucent XAML surface.
- `Acrylic` sets `Window.SystemBackdrop = new DesktopAcrylicBackdrop()` and uses a
  lighter translucent surface tint so the OS acrylic remains visible.
- `Dark` uses no system backdrop and paints an opaque dark surface.
- `Acrylic` and `Dark` reset `WS_EX_LAYERED` so the old transparent mode does not
  leak into the official backdrop modes.

Removed approaches:

- `DwmEnableBlurBehindWindow`.
- Applying manual accent acrylic to the `Acrylic` mode.

Manual Win32 accent is limited to `Transparent`; the `Acrylic` mode uses
`DesktopAcrylicBackdrop`.
