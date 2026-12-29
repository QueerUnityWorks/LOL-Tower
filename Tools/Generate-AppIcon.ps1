param([string]$OutputDirectory = (Join-Path $PSScriptRoot '../Assets/ElementalTactics/Branding'))

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$null = New-Item -ItemType Directory -Path $OutputDirectory -Force
$iconDirectory = (Resolve-Path $OutputDirectory).Path

function Draw-Polygon($Graphics, [string]$Color, [float[]]$Coordinates) {
    $points = [System.Drawing.PointF[]]::new($Coordinates.Length / 2)
    for ($index = 0; $index -lt $points.Length; $index++) {
        $points[$index] = [System.Drawing.PointF]::new($Coordinates[$index * 2], $Coordinates[$index * 2 + 1])
    }
    $brush = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml($Color))
    $Graphics.FillPolygon($brush, $points)
    $brush.Dispose()
}

function Draw-Emblem($Graphics) {
    $ink = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#241C29'))
    $gold = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#F4AB46'))
    $light = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#FFEBAC'))
    $teal = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#116155'))
    try {
        Draw-Polygon $Graphics '#241C29' @(213,434,242,175,445,300,580,300,782,175,811,434,726,585,297,585)
        Draw-Polygon $Graphics '#F4AB46' @(234,426,260,213,443,326,582,326,764,213,790,426,699,566,336,566)
        Draw-Polygon $Graphics '#E57151' @(277,393,289,266,413,353,610,353,735,266,747,393,642,492,371,492)
        $Graphics.FillEllipse($ink, 189, 214, 646, 646)
        $Graphics.FillEllipse($gold, 211, 236, 602, 596)
        $Graphics.FillEllipse($light, 219, 241, 586, 558)
        $Graphics.FillEllipse($ink, 254, 273, 516, 510)
        $Graphics.FillEllipse($teal, 270, 289, 484, 478)
        foreach ($toe in @(@(365,469), @(458,397), @(566,397), @(659,469))) {
            $Graphics.FillEllipse($gold, ($toe[0]-45), ($toe[1]-51), 90, 120)
            $Graphics.FillEllipse($light, ($toe[0]-45), ($toe[1]-55), 90, 105)
        }
        $pads = @(@(512,564), @(449,618), @(575,618))
        foreach ($pad in $pads) {
            $Graphics.FillEllipse($gold, ($pad[0]-86), ($pad[1]-68), 172, 166)
        }
        foreach ($pad in $pads) {
            $Graphics.FillEllipse($light, ($pad[0]-86), ($pad[1]-81), 172, 155)
        }
    } finally {
        $ink.Dispose()
        $gold.Dispose()
        $light.Dispose()
        $teal.Dispose()
    }
}

foreach ($variant in @('RuneExpeditionIcon', 'RuneExpeditionBackground', 'RuneExpeditionForeground')) {
    $bitmap = [System.Drawing.Bitmap]::new(2048, 2048)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.ScaleTransform(2, 2)
    $graphics.Clear([System.Drawing.Color]::Transparent)
    if ($variant -ne 'RuneExpeditionForeground') {
        $gradient = [System.Drawing.Drawing2D.LinearGradientBrush]::new([System.Drawing.Point]::new(0, 0), [System.Drawing.Point]::new(1024, 1024), [System.Drawing.ColorTranslator]::FromHtml('#166658'), [System.Drawing.ColorTranslator]::FromHtml('#08222A'))
        $graphics.FillRectangle($gradient, 0, 0, 1024, 1024)
        $gradient.Dispose()
    }
    if ($variant -eq 'RuneExpeditionIcon') {
        $pen = [System.Drawing.Pen]::new([System.Drawing.ColorTranslator]::FromHtml('#F6BD57'), 9)
        $graphics.DrawEllipse($pen, 106, 106, 812, 812)
        $pen.Dispose()
        $pen = [System.Drawing.Pen]::new([System.Drawing.ColorTranslator]::FromHtml('#67977D'), 3)
        $graphics.DrawEllipse($pen, 124, 124, 776, 776)
        $pen.Dispose()
        foreach ($center in @(@(166,512), @(858,512))) {
            Draw-Polygon $graphics '#E9B85D' @($center[0],($center[1]-19),($center[0]+13),$center[1],$center[0],($center[1]+19),($center[0]-13),$center[1])
        }
        Draw-Emblem $graphics
    }
    if ($variant -eq 'RuneExpeditionForeground') {
        $graphics.TranslateTransform(512, 512)
        $graphics.ScaleTransform(0.84, 0.84)
        $graphics.TranslateTransform(-512, -512)
        Draw-Emblem $graphics
    }
    $graphics.Dispose()
    $finalBitmap = [System.Drawing.Bitmap]::new(1024, 1024)
    $resizeGraphics = [System.Drawing.Graphics]::FromImage($finalBitmap)
    if ($variant -ne 'RuneExpeditionForeground') {
        $resizeGraphics.Clear([System.Drawing.ColorTranslator]::FromHtml('#0B3636'))
    }
    $resizeGraphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $resizeGraphics.DrawImage($bitmap, 0, 0, 1024, 1024)
    $finalBitmap.Save((Join-Path $iconDirectory "$variant.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $resizeGraphics.Dispose()
    $finalBitmap.Dispose()
    $bitmap.Dispose()
}
Get-ChildItem -LiteralPath $iconDirectory -Filter '*.png' | Select-Object Name, Length
