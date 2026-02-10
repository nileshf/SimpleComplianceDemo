function Test-Function {
    param([string]$Param1)
    
    try {
        Write-Host "In try"
        
        if ($true) {
            Write-Host "In if"
            
            if ($true) {
                Write-Host "In nested if 1"
                @() | ForEach-Object {
                    Write-Host "In ForEach 1"
                }
            }
            
            if ($true) {
                Write-Host "In nested if 2"
                @() | ForEach-Object {
                    Write-Host "In ForEach 2"
                }
            }
        }
        
        return "success"
    }
    catch {
        return "error"
    }
}

Test-Function -Param1 "test"
