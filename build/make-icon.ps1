# Package the supplied artwork into multi-resolution Windows icons.
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
$assets = Join-Path $PSScriptRoot "../src/VaKey.Win/Assets"

foreach ($name in "vakey-icon", "vakey-vie", "vakey-eng") {
    $out = Join-Path $assets "$name.ico"
    $source = [Drawing.Image]::FromFile((Join-Path $assets "$name.png"))
    try {
        $images = foreach ($s in 16, 20, 24, 32, 40, 48, 64, 128, 256) {
            $bmp = [Drawing.Bitmap]::new($s, $s)
            $g = [Drawing.Graphics]::FromImage($bmp)
            $ms = [IO.MemoryStream]::new()
            try {
                $g.InterpolationMode = 'HighQualityBicubic'
                $g.PixelOffsetMode = 'HighQuality'
                $scale = $s / [Math]::Max($source.Width, $source.Height)
                $w = [int][Math]::Round($source.Width * $scale)
                $h = [int][Math]::Round($source.Height * $scale)
                $rect = [Drawing.Rectangle]::new([int](($s - $w) / 2), [int](($s - $h) / 2), $w, $h)
                $g.DrawImage($source, $rect)
                $bmp.Save($ms, [Drawing.Imaging.ImageFormat]::Png)
                , @($s, $ms.ToArray())
            } finally {
                $g.Dispose()
                $bmp.Dispose()
                $ms.Dispose()
            }
        }
    } finally {
        $source.Dispose()
    }
    # Định dạng ICO: header + thư mục + dữ liệu PNG
    $fs = [System.IO.File]::Create($out)
    $bw = New-Object System.IO.BinaryWriter $fs
    $bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$images.Count)
    $offset = 6 + 16 * $images.Count
    foreach ($img in $images) {
        $s = $img[0]; $data = $img[1]
        $dim = if ($s -ge 256) { 0 } else { $s }
        $bw.Write([byte]$dim); $bw.Write([byte]$dim); $bw.Write([byte]0); $bw.Write([byte]0)
        $bw.Write([uint16]1); $bw.Write([uint16]32)
        $bw.Write([uint32]$data.Length); $bw.Write([uint32]$offset)
        $offset += $data.Length
    }
    foreach ($img in $images) { $bw.Write([byte[]]$img[1]) }
    $bw.Close()
    Write-Host "Đã tạo $out"
}
