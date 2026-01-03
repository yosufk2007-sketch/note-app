Imports System.Diagnostics.Eventing
Imports System.Drawing.Printing
Imports System.IO
Imports NHunspell

Imports System.Text.RegularExpressions

Public Class Form1

    Sub myopen()
        With OpenFileDialog1

            .InitialDirectory = "c:\\"
            .Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
            .FilterIndex = 1
            .RestoreDirectory = True
            .ShowDialog()
        End With
        RichTextBox1.Clear()
        If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then

            Dim lines() As String = File.ReadAllLines(OpenFileDialog1.FileName)



            For Each line As String In lines

                RichTextBox1.Lines = IO.File.ReadAllLines(OpenFileDialog1.FileName)


            Next

        End If
    End Sub
    Private Sub CheckSpelling()
        Dim hunspell As Hunspell
        Dim rtb As RichTextBox = RichTextBox1

        ' Reset formatting
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.DeselectAll()

        Dim text As String = rtb.Text
        Dim matches = Regex.Matches(text, "\b[\w']+\b")

        For Each m As Match In matches
            Dim word As String = m.Value

            If Not Hunspell.Spell(word) Then
                rtb.Select(m.Index, m.Length)
                rtb.SelectionColor = Color.Red
            End If
        Next

        rtb.DeselectAll()
    End Sub

    Sub mysave()
        With SaveFileDialog1
            .Title = "Save Text File"
            .Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            .DefaultExt = "txt"
            .AddExtension = True
            .OverwritePrompt = True
            .ShowDialog()
        End With
        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then

            If String.IsNullOrWhiteSpace(RichTextBox1.Text) Then
                MessageBox.Show("There is no text to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If


            File.WriteAllText(SaveFileDialog1.FileName, RichTextBox1.Text)
            MessageBox.Show("File saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub
    Sub myprint()
        With PrintDialog1
            .Document = PrintDocument1
            .AllowSomePages = True
            .ShowDialog()
        End With
        If PrintDialog1.ShowDialog() = DialogResult.OK Then

            PrintDocument1.PrinterSettings = PrintDialog1.PrinterSettings


            PrintDocument1.Print()
        End If
    End Sub
    Private Sub PrintToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintToolStripMenuItem.Click
        mysave()
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub SaveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click
        myopen()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Dim hunspell As Hunspell
        'Hunspell = New Hunspell("Dictionaries\en_US.aff", "Dictionaries\en_US.dic")
    End Sub

    Private Sub RichTextBox1_TextChanged_1(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        myprint()

    End Sub

    Private Sub OpenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        Dim result As DialogResult
        result = MessageBox.Show("Do you want to Save the Document?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            mysave()
        ElseIf result = DialogResult.No Then

            RichTextBox1.Text = ""
        End If



    End Sub

    Private Sub ExitToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem1.Click
        System.Environment.Exit(0)
    End Sub

    Private Sub CutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CutToolStripMenuItem.Click
        If RichTextBox1.SelectionLength > 0 Then
            RichTextBox1.Cut()
        End If
    End Sub

    Private Sub CopyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem.Click
        If RichTextBox1.SelectionLength > 0 Then
            RichTextBox1.Copy()
        End If
    End Sub

    Private Sub PasteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PasteToolStripMenuItem.Click
        If Clipboard.ContainsText Then

            RichTextBox1.Paste()
        End If
    End Sub

    Private Sub ZoomToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ZoomToolStripMenuItem.Click

    End Sub

    Private Sub ZoomOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ZoomOutToolStripMenuItem.Click
        FontDialog1.ShowDialog()
        RichTextBox1.Font = FontDialog1.Font
        RichTextBox1.ForeColor = FontDialog1.Color



    End Sub

    Private Sub ZoomInToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ZoomInToolStripMenuItem.Click
        If RichTextBox1.ZoomFactor < 64 Then
            RichTextBox1.ZoomFactor += 0.2F


        End If
    End Sub

    Private Sub ZoomOutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ZoomOutToolStripMenuItem1.Click
        If RichTextBox1.ZoomFactor < 64 Then
            RichTextBox1.ZoomFactor -= 0.2F


        End If
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        AboutBox1.Show()


    End Sub

    Private Sub FontToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub
    Private Sub WordCountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WordCountToolStripMenuItem.Click

        Dim words = RichTextBox1.Text
        Dim ch As Char
        Dim wcount As Integer
        wcount = 1
        Dim stlength As Integer = words.Length

        For x = 1 To stlength
            ch = Mid(words, x, 1)
            If ch = " " Then
                wcount = wcount + 1
            End If
        Next

        MessageBox.Show(" Total Characters  are =" & stlength & " The words=" & wcount)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        ColorDialog1.ShowDialog()
        RichTextBox1.ForeColor = ColorDialog1.Color


    End Sub

    Private Sub ChangeBackgroundToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangeBackgroundToolStripMenuItem.Click
        ColorDialog1.ShowDialog()
        RichTextBox1.BackColor = ColorDialog1.Color
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        If Clipboard.ContainsText Then

            RichTextBox1.Paste()
        End If
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If RichTextBox1.SelectionLength > 0 Then
            RichTextBox1.Cut()
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        If RichTextBox1.SelectionLength > 0 Then
            RichTextBox1.Copy()
        End If
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click

        CheckSpelling()
    End Sub
End Class
