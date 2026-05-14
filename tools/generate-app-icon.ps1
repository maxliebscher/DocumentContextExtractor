Add-Type -AssemblyName System.Drawing

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$target = Join-Path $root 'assets\icons\app.ico'
$sizes = @(16, 24, 32, 48, 64, 128, 256)
$pngs = New-Object System.Collections.Generic.List[byte[]]

function Scale-Value([int]$size, [double]$value) {
    return [single]($value * $size / 256.0)
}

function New-Brush([string]$hex) {
    return New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($hex))
}

function New-RoundPen([string]$hex, [int]$size, [double]$width) {
    $pen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml($hex)), (Scale-Value $size $width)
    $pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    return $pen
}

function New-RoundRect([int]$size, [double]$x, [double]$y, [double]$w, [double]$h, [double]$r) {
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = Scale-Value $size ($r * 2)
    $xx = Scale-Value $size $x
    $yy = Scale-Value $size $y
    $ww = Scale-Value $size $w
    $hh = Scale-Value $size $h
    $path.AddArc($xx, $yy, $d, $d, 180, 90)
    $path.AddArc($xx + $ww - $d, $yy, $d, $d, 270, 90)
    $path.AddArc($xx + $ww - $d, $yy + $hh - $d, $d, $d, 0, 90)
    $path.AddArc($xx, $yy + $hh - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    return $path
}

foreach ($size in $sizes) {
    $bitmap = New-Object System.Drawing.Bitmap $size, $size
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.Clear([System.Drawing.Color]::Transparent)

    $bg = New-RoundRect $size 0 0 256 256 54
    $graphics.FillPath((New-Brush '#2c1820'), $bg)

    $doc = New-RoundRect $size 58 40 140 176 20
    $graphics.FillPath((New-Brush '#fffafa'), $doc)
    $graphics.DrawPath((New-RoundPen '#ead1d7' $size 8), $doc)

    $linePen = New-RoundPen '#2c1820' $size 11
    $graphics.DrawLine($linePen, (Scale-Value $size 84), (Scale-Value $size 80), (Scale-Value $size 172), (Scale-Value $size 80))
    $graphics.DrawLine($linePen, (Scale-Value $size 84), (Scale-Value $size 108), (Scale-Value $size 146), (Scale-Value $size 108))
    $graphics.DrawLine($linePen, (Scale-Value $size 84), (Scale-Value $size 160), (Scale-Value $size 156), (Scale-Value $size 160))
    $graphics.DrawLine($linePen, (Scale-Value $size 84), (Scale-Value $size 188), (Scale-Value $size 136), (Scale-Value $size 188))

    $mark = New-RoundRect $size 76 124 104 24 12
    $graphics.FillPath((New-Brush '#982447'), $mark)
    $graphics.DrawLine((New-RoundPen '#ffffff' $size 8), (Scale-Value $size 96), (Scale-Value $size 136), (Scale-Value $size 160), (Scale-Value $size 136))
    $graphics.DrawLine((New-RoundPen '#982447' $size 12), (Scale-Value $size 58), (Scale-Value $size 136), (Scale-Value $size 36), (Scale-Value $size 136))
    $graphics.DrawLine((New-RoundPen '#982447' $size 12), (Scale-Value $size 198), (Scale-Value $size 136), (Scale-Value $size 220), (Scale-Value $size 136))

    $memory = New-Object System.IO.MemoryStream
    $bitmap.Save($memory, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngs.Add($memory.ToArray())

    $graphics.Dispose()
    $bitmap.Dispose()
    $memory.Dispose()
}

$stream = [System.IO.File]::Create($target)
$writer = New-Object System.IO.BinaryWriter $stream
$writer.Write([UInt16]0)
$writer.Write([UInt16]1)
$writer.Write([UInt16]$sizes.Count)

$offset = 6 + (16 * $sizes.Count)
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $size = $sizes[$i]
    $bytes = $pngs[$i]
    $dimension = if ($size -eq 256) { 0 } else { $size }

    $writer.Write([byte]$dimension)
    $writer.Write([byte]$dimension)
    $writer.Write([byte]0)
    $writer.Write([byte]0)
    $writer.Write([UInt16]1)
    $writer.Write([UInt16]32)
    $writer.Write([UInt32]$bytes.Length)
    $writer.Write([UInt32]$offset)
    $offset += $bytes.Length
}

foreach ($bytes in $pngs) {
    $writer.Write($bytes)
}

$writer.Dispose()
$stream.Dispose()

Write-Output $target
