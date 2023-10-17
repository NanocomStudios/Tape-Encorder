Public Class Form1
    Dim loadloc As String
    Dim saveloc As String
    Dim mem() As Byte
    Dim aud(1) As Byte
    Dim audi(0) As Byte


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        OpenFileDialog1.ShowDialog()
        If OpenFileDialog1.FileName = "" Then
        Else
            loadloc = OpenFileDialog1.FileName
            SaveFileDialog1.ShowDialog()
            If SaveFileDialog1.FileName = "" Then
            Else
                saveloc = SaveFileDialog1.FileName
                If My.Computer.FileSystem.FileExists(saveloc) Then
                    My.Computer.FileSystem.DeleteFile(saveloc)
                End If
                '---------------------------------------------------------------------------------------

                mem = My.Computer.FileSystem.ReadAllBytes(loadloc)

                Dim tmp As Integer = 0

                Do Until tmp = 250
                    addToFile(255)
                    tmp += 1
                Loop

                tmp = 0

                Do Until tmp = 1
                    addToFile(0)
                    tmp += 1
                Loop
                tmp = 0

                'Do Until tmp = 20
                'addToFile(15)
                'tmp += 1
                'Loop
                'tmp = 0


                For Each item In mem
                    addToFile(item)
                Next

                addToFile(0)



            End If
        End If
    End Sub

    Sub addToFile(ByVal inp As Byte)

        Dim bin As Integer
        Dim output As String
        While inp <> 0
            If inp Mod 2 = 0 Then
                bin = 0
            Else
                bin = 1
            End If
            inp = inp \ 2
            output = Convert.ToString(bin) + output
        End While

        If output Is Nothing Then
            output = "00000000"
        End If

        Select Case output.Length
            Case 1
                output = "0000000" + output
            Case 2
                output = "000000" + output
            Case 3
                output = "00000" + output
            Case 4
                output = "0000" + output
            Case 5
                output = "000" + output
            Case 6
                output = "00" + output
            Case 7
                output = "0" + output
        End Select

        Dim binchr() As Char
        binchr = output.ToCharArray

        '-----------------------------------------------------------------------

        For Each item In binchr
            If item = "1" Then

                Dim tmp As Integer = 0

                Do Until tmp = 22
                    addItem(255)
                    tmp += 1
                Loop
                tmp = 0

                Do Until tmp = 22
                    addItem(0)
                    tmp += 1
                Loop
                tmp = 0

            Else
                Dim tmp As Integer = 0

                Do Until tmp = 11
                    addItem(255)
                    tmp += 1
                Loop
                tmp = 0

                Do Until tmp = 11
                    addItem(0)
                    tmp += 1
                Loop
                tmp = 0
            End If
        Next



    End Sub

    Sub addItem(ByVal inp As Byte)
        'Array.Resize(aud, aud.Length + 1)
        'aud(aud.Length - 1) = inp
        audi(0) = inp
        My.Computer.FileSystem.WriteAllBytes(saveloc, audi, True)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
