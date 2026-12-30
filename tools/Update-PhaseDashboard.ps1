param([switch]$Check)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$ledger = Join-Path $root 'engineering/RESEARCH-EXECUTION-LEDGER.md'
$lines = Get-Content -LiteralPath $ledger
$items = @()
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match '^- \[([ xX])\] ([TRPCG]-\d+) — (.*)$') {
        $done = $Matches[1] -ne ' '
        $id = $Matches[2]
        $detail = $Matches[3]
        $title = ($detail -split ' \| ')[0]
        if ($id.StartsWith('P-')) { $title = 'Archive page ' + $id.Substring(2) }
        if ($id.StartsWith('R-')) { $title = 'Supplemental finding ' + $id.Substring(2) }
        $items += [pscustomobject]@{ Id=$id; Title=$title; Done=$done; Detail=$detail; Line=$i+1 }
    }
}
$phaseDirectory = Join-Path $root 'phases'
if (-not $Check) { New-Item -ItemType Directory -Force -Path $phaseDirectory | Out-Null }
$definitions = @(
    @{ Number='01'; Title='Research recovery'; Intro='Review each archived page for distinct findings. Preserve originals and record the source of new explanations.'; Prefix='P' },
    @{ Number='02'; Title='Technical application'; Intro='Evaluate each technique and record its evidence-backed disposition. A checked item means the disposition is recorded.'; Prefix='TRG' },
    @{ Number='03'; Title='Production implementation'; Intro='Track findings verified in production or verified as already present. Other dispositions remain unchecked here.'; Prefix='TRG' },
    @{ Number='04'; Title='Integrated optimization'; Intro='Compare calculator predictions with measured outcomes on matched workloads. Record hardware, revision and limitations.'; Prefix='C' }
)
$summary = @()
foreach ($definition in $definitions) {
    $selected = @($items | Where-Object { $definition.Prefix.Contains($_.Id.Substring(0,1)) })
    $rows = @()
    $completed = 0
    foreach ($item in $selected) {
        $done = $item.Done
        if ($definition.Number -eq '03') { $done = $done -and $item.Detail -match 'VERIFIED-IN-PRODUCTION|ALREADY-PRESENT-VERIFIED' }
        if ($definition.Number -eq '04') { $done = $done -and $item.Detail -match 'MEASURED|VERIFIED-IN-PRODUCTION' }
        if ($done) { $completed++; $mark = 'x' } else { $mark = ' ' }
        $title = $item.Title -replace '\[archive page\]\([^)]+\)', 'Archive page' -replace '\|', '·'
        $rows += "- [$mark] [$($item.Id)](../engineering/RESEARCH-EXECUTION-LEDGER.md#L$($item.Line)) — $title"
    }
    $summary += "| $($definition.Number) | $completed / $($selected.Count) |"
    $content = @(
        "# Phase $($definition.Number) — $($definition.Title)", '',
        '[Phase dashboard](../PHASES.md) · [Research hub](../RESEARCH-HUB.md)', '',
        $definition.Intro, '',
        "Completed in this view: $completed / $($selected.Count).", '',
        'This view is generated from the execution ledger. Edit the ledger and its evidence first, then run the dashboard updater.', ''
    ) + $rows
    $destination = Join-Path $phaseDirectory ("PHASE-$($definition.Number).md")
    $rendered = ($content -join "`n") + "`n"
    if ($Check) {
        if (-not (Test-Path -LiteralPath $destination) -or (Get-Content -Raw -LiteralPath $destination).Replace("`r`n","`n") -ne $rendered) {
            throw "Phase view is out of date: $destination"
        }
    } else {
        [System.IO.File]::WriteAllText($destination, $rendered, [System.Text.UTF8Encoding]::new($false))
    }
}
Write-Output ($summary -join "`n")
