Sub AnalizaFunctie()
    Dim ws As Worksheet
    Dim a As Double, b As Double, h As Double
    Dim x As Double
    Dim row As Integer
    Dim lastRow As Integer
    
    Set ws = ActiveSheet
    
    ws.Range("D2:E1000").ClearContents
    ws.Range("D2:E1000").Interior.ColorIndex = xlNone
    ws.Range("B5:B9").ClearContents
    
    On Error Resume Next
    a = ws.Range("B1").Value
    b = ws.Range("B2").Value
    h = ws.Range("B3").Value
    On Error GoTo 0
    
    If h <= 0 Or a > b Then
        MsgBox "Проверьте параметры: a <= b и h > 0", vbCritical
        Exit Sub
    End If
    
    ws.Range("D1").Value = "x"
    ws.Range("E1").Value = "f(x)"
    
    row = 2
    x = a
    
    Do While x <= b + 0.000001
        ws.Cells(row, 4).Value = x
        
        ws.Cells(row, 5).Formula = "=D" & row & "^2 - 4*D" & row & " + 3"
        
        If Round(ws.Cells(row, 5).Value, 5) = 0 Then
            ws.Cells(row, 5).Interior.Color = RGB(144, 238, 144)
        End If
        
        row = row + 1
        x = x + h
    Loop
    
    lastRow = row - 1
    
    ws.Range("B5").Formula = "=MIN(E2:E" & lastRow & ")"
    
    ws.Range("B6").Formula = "=MAX(E2:E" & lastRow & ")"
    
    ws.Range("B7").Formula = "=AVERAGE(E2:E" & lastRow & ")"
    
    ws.Range("B8").Formula = "=COUNTIF(E2:E" & lastRow & ", "">0"")"
    
    ws.Range("B9").Formula = "=COUNTIF(E2:E" & lastRow & ", 0)"
    
    ws.Range("A5").Value = "Min:"
    ws.Range("A6").Value = "Max:"
    ws.Range("A7").Value = "Media:"
    ws.Range("A8").Value = "Pozitive:"
    ws.Range("A9").Value = "Radacini:"
    
    MsgBox "Analiza completa! Tabelul a fost generat.", vbInformation
End Sub