# Shows what lyrics sites answer in the built-in browser. Only for finding sites to start with.
Add-Type -AssemblyName System.Windows.Forms
foreach ($url in 'https://www.google.com/search?q=queen+bohemian+rhapsody+lyrics', 'https://genius.com/search?q=queen+bohemian+rhapsody',
    'https://www.bing.com/search?q=queen+bohemian+rhapsody+lyrics', 'https://duckduckgo.com/?q=queen+bohemian+rhapsody+lyrics', 'https://html.duckduckgo.com/html/?q=queen+bohemian+rhapsody+lyrics') {
    $form = New-Object Windows.Forms.Form; $form.Width = 1000; $form.Height = 700
    $web = New-Object Windows.Forms.WebBrowser; $web.Dock = 'Fill'; $web.ScriptErrorsSuppressed = $true
    $form.Controls.Add($web); $form.Show(); $web.Navigate($url)
    $end = (Get-Date).AddSeconds(20)
    while ((Get-Date) -lt $end) { [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 50 }
    $text = if ($web.Document -and $web.Document.Body) { $web.Document.Body.InnerText } else { '' }
    "=== $url`n-> $($web.Url) [$($web.DocumentTitle)] $($text.Length) characters"
    ($text -replace '\s+', ' ').Substring(0, [Math]::Min(700, ($text -replace '\s+', ' ').Length))
    $form.Dispose()
}
