param(
    [string]$Base = 'http://localhost:62999',
    [string]$AppName = 'app1',
    [string]$ContainerName = 'dispensador',
    [string]$SubscriptionName = 'sub1'
)

Write-Host "Base URL: $Base"
$headers = @{ 'Content-Type' = 'application/json' }

try {
    Write-Host "1) Creating application: $AppName"
    $body = '{"res-type":"application","resource-name":"' + $AppName + '"}'
    $resp = Invoke-RestMethod -Uri "$Base/api/somiod" -Method Post -Headers $headers -Body $body
    Write-Host "Response:"; $resp | Format-List
} catch {
    Write-Host "Failed to create application:`n$($_.Exception.Message)" -ForegroundColor Red
}

try {
    Write-Host "`n2) Creating container: $ContainerName"
    $body = '{"res-type":"container","resource-name":"' + $ContainerName + '"}'
    $resp = Invoke-RestMethod -Uri "$Base/api/somiod/$AppName" -Method Post -Headers $headers -Body $body
    Write-Host "Response:"; $resp | Format-List
} catch {
    Write-Host "Failed to create container:`n$($_.Exception.Message)" -ForegroundColor Red
}

try {
    Write-Host "`n3) Creating subscription (endpoint -> internal notifications endpoint)"
    $endpoint = "$Base/api/somiod/$AppName/notifications"
    $body = '{"res-type":"subscription","resource-name":"' + $SubscriptionName + '","evt":1,"endpoint":"' + $endpoint + '"}'
    $resp = Invoke-RestMethod -Uri "$Base/api/somiod/$AppName/$ContainerName/subs" -Method Post -Headers $headers -Body $body
    Write-Host "Response:"; $resp | Format-List
} catch {
    Write-Host "Failed to create subscription:`n$($_.Exception.Message)" -ForegroundColor Red
}

try {
    Write-Host "`n4) Creating content-instance to trigger notification"
    $body = '{"res-type":"content-instance","resource-name":"ci1","content-type":"text/plain","content":"motion detected"}'
    $resp = Invoke-RestMethod -Uri "$Base/api/somiod/$AppName/$ContainerName" -Method Post -Headers $headers -Body $body
    Write-Host "Response:"; $resp | Format-List
} catch {
    Write-Host "Failed to create content-instance:`n$($_.Exception.Message)" -ForegroundColor Red
}

Start-Sleep -Seconds 1

try {
    Write-Host "`n5) Listing saved notifications for application $AppName"
    $list = Invoke-RestMethod -Uri "$Base/api/somiod/$AppName/notifications" -Method Get -Headers @{ 'Accept' = 'application/json' }
    if (-not $list -or $list.Count -eq 0) {
        Write-Host "No notification files found. Check App_Data/$AppName on server or subscription endpoint." -ForegroundColor Yellow
    } else {
        Write-Host "Found notifications:"; $list | Format-Table
        $first = $list[0].fileName
        Write-Host "`n6) Downloading first notification: $first"
        $outPath = Join-Path -Path $PSScriptRoot -ChildPath $first
        Invoke-WebRequest -Uri "$Base/api/somiod/$AppName/notifications/$first" -Method Get -OutFile $outPath
        Write-Host "Saved to: $outPath"
    }
} catch {
    Write-Host "Failed to list/download notifications:`n$($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "\nDone. If something falhou, verifica o output do Visual Studio e as permissões de escrita em App_Data."