Public Class Form1
    Dim lasttime As String = "0600"
    Dim thetimetable As New cTimetable
    Dim subject As cSubject
    Dim err As New ErrorProvider()
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles button1.Click 'generate final tiemtable
        'need to check studyperiodtotal > taskstypetotaltime + time for the test
        'nned to check there is enough study period for total 
        Call generatestudyperiod()
        Call dotopictask()
        Call thetimetable.setupqueue()
        Call thetimetable.allocatetaskstostudytime(subject)

        '''next allocate tasktypes to study period based on time of day eg morning

        FrmFinalTimetable.subject = subject
        FrmFinalTimetable.revisionstartdate = TxtRevisionStartdate.Text
        FrmFinalTimetable.revisiondeadline = txtRevisiondeadline.Text
        FrmFinalTimetable.thetimetable = thetimetable
        'Call thetimetable.setupqueue() 'setup the queue for studyperiod with topics and tasks
        Call FrmFinalTimetable.gothroughweeks()
        FrmFinalTimetable.Show()

    End Sub
    Sub dotopictask()
        For Each t In subject.Topiclist
            t.allocatetasks()
        Next
    End Sub
    Public Sub generatestudyperiod()
        Dim week As cWeek
        'Dim spaceplace As Integer
        'spaceplace = DataGridView1.Columns(1).HeaderText.IndexOf(" ")
        'week.startdate = DataGridView1.Columns(1).HeaderText.Substring(spaceplace + 1, 10)

        Dim c As Integer
        Dim r As Integer
        Dim numberofweeks As Integer
        Dim numberofdaysleft As Integer
        numberofweeks = numofweeks()
        numberofdaysleft = numofdaysleft()
        Dim lastday As Integer = 7
        Dim completedweeks As Integer = 0
        If numberofweeks = 0 Then
            lastday = numberofdaysleft
        End If

        Do
            'below loop works for one week, assume has starts on monday
            week = New cWeek
            If completedweeks = 0 Then
                week.startdate = TxtRevisionStartdate.Text

            Else
                week.startdate = TxtRevisionStartdate.Text
                week.startdate = week.startdate.AddDays(completedweeks * 7)
            End If

            For c = 1 To lastday ''''''''''''''''''''''''''''''''''''''''''''''' check lastday
                r = 0

                While r < 47

                    If DataGridView1(c, r).Style.BackColor = Color.Green Then 'assign properties to every selected period
                        Dim astudyperiod As New cStudyPeriod

                        astudyperiod.StudyDate = week.startdate.AddDays(c - 1)

                        astudyperiod.starttime = DataGridView1(0, r).Value
                        'If DataGridView1(0, r).Value < 1300 Then
                        '    astudyperiod.TimeType = "Morning"
                        'ElseIf DataGridView1(0, r).Value < 1800 And DataGridView1(0, r).Value > 1200 Then
                        '    astudyperiod.TimeType = "afternoon"
                        'ElseIf DataGridView1(0, r).Value < 1800 And DataGridView1(0, r).Value > 1200 Then
                        '    astudyperiod.TimeType = "evening"
                        'End If
                        astudyperiod.PeriodLength = checkstudylength(r, c)
                        'set each property to something
                        r = (astudyperiod.PeriodLength / 30) + r
                        week.weeklylist.Add(astudyperiod) 'add studyperiod to weeklylist
                    Else
                        r = r + 1
                    End If
                End While

            Next
            completedweeks = completedweeks + 1
            If completedweeks = numberofweeks Then
                lastday = numberofdaysleft
            End If
            thetimetable.weeks.Add(week)
        Loop Until completedweeks = numberofweeks + 1 Or completedweeks = 0 '  goes into the next week depending on how many days are left over


    End Sub
    Function checkstudylength(ByVal startrow As Integer, column As Integer)
        Dim counter As Integer
        counter = startrow
        Dim studylength As Integer = 0
        Do
            If DataGridView1(column, counter).Style.BackColor = Color.Green Then
                studylength = studylength + 30

            End If
            counter = counter + 1

        Loop Until DataGridView1(column, counter).Style.BackColor <> Color.Green

        Return studylength
    End Function

    Function drawtimes(ByVal counter As Integer)
        Dim coord As Point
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


    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        If DataGridView1.CurrentCell.Style.BackColor = Color.Green Then
            DataGridView1.CurrentCell.Style.BackColor = Color.White
        Else
            DataGridView1.CurrentCell.Style.BackColor = Color.Green
        End If
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'need to add validation*********************************
        FileOpen(1, "initialinfo.txt", OpenMode.Append)
        PrintLine(1, txtSubject.Text)
        PrintLine(1, txtCurrentgrade.Text)
        PrintLine(1, txtTargetgrade.Text)
        PrintLine(1, TxtRevisionStartdate.Text)
        PrintLine(1, txtRevisiondeadline.Text)
        frmTopicrating.Show()
        subject = New cSubject
        'file structure :
        'topic name
        'reputation of :
        'task type, list of task to do
        Dim tasktype As String
        Dim taskline As String
        Dim temp As String
        FileOpen(2, txtSubject.Text & ".txt", OpenMode.Input)
        temp = LineInput(2)
        Do 'get a topic name then loop around each task type for that topic, then loop for next topic

            Dim aTopic As New cTopic
            aTopic.TopicName = LineInput(2)
            Do
                taskline = LineInput(2)
                If taskline <> "topic" Then


                    Dim items() As String
                    items = Split(taskline, ",")
                    Dim atasktype As New cTasktype
                    atasktype.TasktypeName = items(0)
                    For counter = 1 To items.Count - 1
                        atasktype.tasks.Add(items(counter))
                    Next
                    aTopic.possibletasktypes.Add(atasktype)
                    'If Not EOF(2) Then
                    '    temp = LineInput(2) ''''''''''''not readin

                    'End If
                End If
            Loop Until EOF(2) Or taskline = "topic"

            subject.Topiclist.Add(aTopic)

        Loop Until EOF(2)
        Subject.SubjectName = txtSubject.Text
        For counter = 1 To 48
            Me.DataGridView1.Rows.Add(drawtimes(counter))
        Next
        frmTopicrating.Showtopics(subject)

        'topic
        '        Differentiation
        '        Memorise, formula 
        'Understanding, video, reading textbook, cheatsheet
        'Practice, textbook practice, past paper practice 
        'topic
        '        Integration
        '        Memorise, formula  
        'Understanding, video, reading textbook, cheatsheet
        'Practice, textbook practice, past paper practice 
        'topic
        '        Exponential And logarithms 
        'Memorise, formula  
        'Understanding, video, reading textbook, cheatsheet
        'Practice, textbook practice, past paper practice 

    End Sub
    Function numofdays()
        Dim countdays As Integer
        Dim dt As Date = txtRevisiondeadline.Text
        Dim dt2 As Date = TxtRevisionStartdate.Text
        countdays = DateDiff(DateInterval.Day, dt2, dt)
        Return countdays
    End Function

    Function numofweeks()
        Dim countweeks As Integer
        countweeks = Int(numofdays() / 7)
        Return countweeks

    End Function

    Function numofdaysleft()
        Dim countdaysleft As Integer
        countdaysleft = numofdays() Mod 7 ''''''''''''
        Return countdaysleft
    End Function
    Sub checkvalidationofsubjectname(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtSubject.Validating
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtSubject.Text, "math") Then
            MsgBox("sorry, math is the only subject option we provide so far")
            txtSubject.SelectAll()
        Else
            err.Clear()
        End If
    End Sub
    Sub checkvalidationofcurrentgrade(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCurrentgrade.Validating
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtCurrentgrade.Text, "^[A-Ea-e]+$") Then
            MsgBox("invalid input, please only put your grade,from(A-Ea-e)")
            txtCurrentgrade.SelectAll()
        Else
            err.Clear()
        End If
        If Not txtCurrentgrade.Text.Length = 1 Then
            MsgBox("invalid input, please only put one letter for your grade ")
            txtCurrentgrade.SelectAll()
        Else
            err.Clear()
        End If
    End Sub
    Sub checkvalidationoftargetgrade(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtTargetgrade.Validating
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtTargetgrade.Text, "^[A-Ea-e]+$") Then
            MsgBox("invalid input, please only put your grade,from(A-Ea-e)")
            txtTargetgrade.SelectAll()
        Else
            err.Clear()
        End If
        If Not txtTargetgrade.Text.Length = 1 Then
            MsgBox("invalid input, please only put one letter for your grade")
            txtTargetgrade.SelectAll()
        Else
            err.Clear()
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    'Sub checkvalidationofRevisionStartdate(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TxtRevisionStartdate.Validating
    '    '''''''''revision startdate has to be ealier than revision deadline
    '    If Not System.Text.RegularExpressions.Regex.IsMatch(TxtRevisionStartdate.Text, "^[A-Ea-e]+$") Then ''''''''''''''' format date 
    '        MsgBox("invalid input, please only put form date ")
    '        TxtRevisionStartdate.SelectAll()
    '    Else
    '        err.Clear()
    '    End If

    'End Sub

    'Sub checkvalidationofRevisiondeadline(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtRevisiondeadline.Validating

    '    If Not System.Text.RegularExpressions.Regex.IsMatch(txtRevisiondeadline.Text, "^[A-Ea-e]+$") Then ''''''''''''''' format date 
    '        MsgBox("invalid input, please only put form date ")
    '        txtRevisiondeadline.SelectAll()
    '    Else
    '        err.Clear()
    '    End If
    'End Sub
End Class
