Public Class FrmFinalTimetable
    Public subject As cSubject
    Dim lasttime As String = "0600"
    Public revisionstartdate As String
    Public revisiondeadline As String
    Dim currentweeknum As Integer = 0
    Public thetimetable As cTimetable
    Public spqueue As New Queue(Of cStudyPeriod)

    Public Sub showdates(ByVal startdate As Date)
        Dim yplace As Integer

        For counter = 1 To 48
            Me.dgvfinaltimetable.Rows.Add(drawtimes(counter))
        Next

        For counter = 1 To 7
            yplace = dgvfinaltimetable.Columns(counter).HeaderText.IndexOf("y")
            dgvfinaltimetable.Columns(counter).HeaderText = dgvfinaltimetable.Columns(counter).HeaderText.Substring(0, yplace + 1) & " " & startdate.AddDays(counter - 1)
        Next

        ''''need to add validation for number of weeks 
        Dim numberofdays As Integer
        Dim dt As Date = Convert.ToDateTime(revisiondeadline)
        Dim dt2 As Date = Convert.ToDateTime(revisionstartdate)
        Dim intDays As Integer
        numberofdays = DateDiff(DateInterval.Day, dt2, dt)
        intDays = Microsoft.VisualBasic.DateDiff(DateInterval.Day, dt, dt2)

    End Sub
    Function drawtimes(ByVal counter As Integer)
        Dim hours As Integer = 0
        Dim alabel As String
        alabel = lasttime

        If counter > 1 Then
            If counter Mod 2 = 1 Then
                alabel = Val(alabel) + 100 - 30
            Else
                alabel = Val(alabel) + 30
                If counter = 38 Then
                    alabel = "0" & alabel
                End If
            End If
            If Val(alabel) < 1000 Then
                alabel = "0" & alabel
            End If
            If Val(alabel) = 2400 Then
                alabel = "0000"
            End If
            lasttime = alabel
        End If

        Return alabel
    End Function

    Private Sub btnnextweek_Click(sender As Object, e As EventArgs) Handles btnnextweek.Click
        Call blanklastweek()
        currentweeknum = currentweeknum + 1
        Call gothroughweeks()

    End Sub
    Sub blanklastweek()
        For r = 0 To 47
            For c = 1 To 7
                dgvfinaltimetable.Rows(r).Cells(c).Value = ""

            Next
        Next
    End Sub
    Sub gothroughweeks()

        Dim aweek As cWeek
        aweek = thetimetable.weeks(currentweeknum)
        Call showdates(aweek.startdate)
        For Each sp In aweek.weeklylist
            If Not sp.topic Is Nothing Then
                Call puttasksintimetable(sp)
            End If
        Next
    End Sub

    Sub puttasksintimetable(ByVal studyperiod As cStudyPeriod)
        'Dim c As Integer
        For r = 0 To 47 'row 0 is 0600
            If dgvfinaltimetable.Rows(r).Cells(0).Value = studyperiod.starttime Then
                dgvfinaltimetable.Rows(r).Cells(finddaynum(studyperiod.StudyDate)).Value = studyperiod.topic.TopicName & studyperiod.task 'find column based on date
                If studyperiod.PeriodLength > 30 Then
                    For r2 = r + 1 To r + ((studyperiod.PeriodLength - 30) / 30)
                        dgvfinaltimetable.Rows(r2).Cells(finddaynum(studyperiod.StudyDate)).Value = studyperiod.topic.TopicName & studyperiod.task 'find column based on date
                    Next
                End If
            End If
        Next
    End Sub
    Function finddaynum(ByVal studydate As Date)
        Dim day As String
        day = studydate.ToString("dddd")
        If day = "Monday" Then
            Return 1
        ElseIf day = "Tuesday" Then
            Return 2
        ElseIf day = "Wednesday" Then
            Return 3
        ElseIf day = "Thursday" Then
            Return 4
        ElseIf day = "Friday" Then
            Return 5
        ElseIf day = "Saturday" Then
            Return 6
        Else ' this is sunday
            Return 7

        End If
    End Function

End Class