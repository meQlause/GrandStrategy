param([string]$Category, [string[]]$Names)
Add-Type -AssemblyName System.Drawing
Set-Location "$PSScriptRoot/results"
if (!$Names) {
    $Names = (Get-Content ../unit_style.json -Raw -Encoding UTF8 | ConvertFrom-Json).catalog.$Category.PSObject.Properties.Name
}
$sheetWidth = if ($Category -notin ('land','air','sea','structure')) { 1592 } else { 1840 }
$canvas = New-Object System.Drawing.Bitmap $sheetWidth, (248 * $Names.Count)
$graphics = [System.Drawing.Graphics]::FromImage($canvas)
$graphics.Clear([System.Drawing.Color]::FromArgb(24,32,41))
$graphics.InterpolationMode = 'HighQualityBicubic'
$font = New-Object System.Drawing.Font 'Consolas', 14
$offset = 0
foreach ($name in $Names) {
    $stats = (Get-Content "$name/stats.json" -Raw | ConvertFrom-Json).tris
    $label = "$name   |   $($stats.lod0) / $($stats.lod1) / $($stats.lod2)"
    $graphics.DrawString($label, $font, [System.Drawing.Brushes]::White, 12, $offset+3)
    $left = 12
    $views = @('turn_front34','top','team_orange','team_blue','team_purple','lods','crop')
    if ($Category -notin ('land','air','sea','structure')) { $views = @('turn_front34','top','lods','crop') }
    foreach ($view in $views) {
        $picture = [System.Drawing.Image]::FromFile("$PWD/shots/${name}_$view.png")
        $width = switch ($view) {
            'turn_front34' { 180 }
            'top' { 180 }
            'lods' { 490 }
            'crop' { 330 }
            default { 180 }
        }
        if ($Category -notin ('land','air','sea','structure')) {
            $width = switch ($view) {
                'lods' { 650 }
                'crop' { 356 }
                default { 261 }
            }
        }
        $height = [int]($picture.Height * $width / $picture.Width)
        $graphics.DrawImage($picture,$left, [int]($offset + 135 - $height / 2), $width, $height)
        $picture.Dispose()
        $left += $width + 13
    }
    $offset += 248
}
$canvas.Save("$PWD/sheet_$Category.png",[System.Drawing.Imaging.ImageFormat]::Png)
$graphics.Dispose()
$font.Dispose()
$canvas.Dispose()
tar -czf "../$Category.tgz" "sheet_$Category.png" @Names (Get-ChildItem shots/*.png | Where-Object {
    $base = $_.BaseName -replace '_(turn_front34|top|team_orange|team_blue|team_purple|lods|crop)$',''
    $Names -contains $base
} | ForEach-Object { "shots/" + $_.Name })
