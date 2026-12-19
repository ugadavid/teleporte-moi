# Reprendre le dégradé et les deux tracés de l'icône Lucide « send » du panneau.
# Les notices ISC et MIT se trouvent dans le document autonome livré avec l'application.
using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
param([Parameter(Mandatory)][string]$Path)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore

$brush = [LinearGradientBrush]::new()
$brush.StartPoint = [Point]::new(0,0)
$brush.EndPoint = [Point]::new(1,1)
$brush.GradientStops.Add([GradientStop]::new([Color]'#249ff1',0))
$brush.GradientStops.Add([GradientStop]::new([Color]'#1459cd',0.62))
$brush.GradientStops.Add([GradientStop]::new([Color]'#614bd0',1))
$pen = [Pen]::new([Brushes]::White,1.85)
$pen.StartLineCap = $pen.EndLineCap = 'Round'
$pen.LineJoin = 'Round'
$send = [Geometry]::Parse('M14.536 21.686 a.5 .5 0 0 0 .937 -.024 l6.5 -19 a.496 .496 0 0 0 -.635 -.635 l-19 6.5 a.5 .5 0 0 0 -.024 .937 l7.93 3.18 a2 2 0 0 1 1.112 1.11 z M21.854 2.147 l-10.94 10.939')
$sizes = 16,20,24,32,40,48,64,96,128,256
$images = foreach ($size in $sizes) {
    $visual = [DrawingVisual]::new()
    $drawing = $visual.RenderOpen()
    $drawing.PushTransform([ScaleTransform]::new($size/32,$size/32))
    $drawing.DrawRoundedRectangle($brush,$null,[Rect]::new(0,0,32,32),10,10)
    $drawing.PushTransform([TranslateTransform]::new(6,6))
    $drawing.PushTransform([ScaleTransform]::new(20/24,20/24))
    $drawing.DrawGeometry($null,$pen,$send)
    $drawing.Close()
    $bmp = [RenderTargetBitmap]::new($size,$size,96,96,[PixelFormats]::Pbgra32)
    $bmp.Render($visual)
    $png = [PngBitmapEncoder]::new()
    $png.Frames.Add([BitmapFrame]::Create($bmp))
    $buffer = [IO.MemoryStream]::new()
    $png.Save($buffer)
    ,$buffer.ToArray()
    $buffer.Dispose()
}
$writer = [IO.BinaryWriter]::new([IO.File]::Open($Path,'CreateNew'))
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Length)
    $offset = 6 + 16*$sizes.Length
    for ($i=0; $i -lt $sizes.Length; $i++) {
        $writer.Write([byte]($sizes[$i]%256))
        $writer.Write([byte]($sizes[$i]%256))
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([int]$images[$i].Length)
        $writer.Write([int]$offset)
        $offset += $images[$i].Length
    }
    foreach ($bytes in $images) { $writer.Write([byte[]]$bytes) }
} finally { $writer.Dispose() }
