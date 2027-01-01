# Redraws src\app.ico from src\EyeArt.cs. Run with Windows PowerShell 5.1.
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot '..\src'
Add-Type -Path "$src\EyeArt.cs" -ReferencedAssemblies System.Drawing
$sizes = 16, 20, 24, 32, 40, 48, 64, 256
$images = foreach ($size in $sizes) {
    $stream = New-Object IO.MemoryStream
    $bitmap = [JinnAwake.EyeArt]::App($size)
    $bitmap.Save($stream, [Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()
    , $stream.ToArray()
}
$out = New-Object IO.BinaryWriter ([IO.File]::Create("$src\app.ico"))
$out.Write([uint16]0); $out.Write([uint16]1); $out.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $side = [byte]($sizes[$i] % 256) # 0 means 256
    $out.Write($side); $out.Write($side); $out.Write([uint16]0); $out.Write([uint16]1); $out.Write([uint16]32)
    $out.Write([uint32]$images[$i].Length); $out.Write([uint32]$offset)
    $offset += $images[$i].Length
}
foreach ($image in $images) { $out.Write([byte[]]$image) }
$out.Close()
