Public Class cTimetable
    Public weeks As New List(Of cWeek)
    Public numberoftests As Integer
    Public timesincelasttest As Integer = 0
    Public thissubject As cSubject
    Public spqueue As New Queue(Of cStudyPeriod)

    Sub setupqueue()
        'populate queue with studyperiod from the weeklylist
        For Each w In weeks
            For Each sp In w.weeklylist
                spqueue.Enqueue(sp)
            Next
        Next
    End Sub
    Sub allocatetaskstostudytime(ByVal subject As cSubject)
        thissubject = subject
        For Each t In subject.Topiclist
            Call processtasktype("Understanding", t)
            Call processtasktype("Memorise", t)
            Call processtasktype("Practice", t)
        Next
    End Sub

    Sub processtasktype(ByVal tasktypename As String, ByVal t As cTopic)
        Dim weekcounter As Integer = 0
        Dim studyperiodcounter As Integer
        Dim timecount As New Integer
        Dim tasktime As New Integer
        Dim testneeded As Boolean
        Dim aweek As cWeek
        'assign task, go through sp queue

        If t.Taskstodo.ContainsKey(tasktypename) Then 'is there a tastodo for that tasktype 'find next avaliable study period
            'aweek = weeks(weekcounter)
            'weekcounter = weekcounter + 1
            studyperiodcounter = 0
            Do ' looping around study period within a week ' if all the study period is used up in a week we needto get the next week***********************************(booleanvariable)

                Dim sp As New cStudyPeriod
                'Do
                'sp = aweek.weeklylist(studyperiodcounter)
                sp = spqueue.Dequeue ' assume one studyperiod has been clicked 
                'studyperiodcounter = studyperiodcounter + 1
                'If studyperiodcounter = aweek.weeklylist.Count Then
                '    aweek = weeks(weekcounter)
                '    weekcounter = weekcounter + 1
                '    studyperiodcounter = 0
                'End If
                'Loop Until sp.topic Is Nothing Or studyperiodcounter = aweek.weeklylist.Count
                If sp.topic Is Nothing Then ' assign task 
                        sp.topic = t
                        Dim atasktype As New cTasktype
                        atasktype = t.Taskstodo(tasktypename)
                        tasktime = atasktype.Tasktime 'get dictionary value which is a list, and take a random place on the list, and allocate this word to sp task

                        sp.task = atasktype.tasks(Int(Rnd() * atasktype.tasks.Count)) 'got a random task and allocate it to study period
                        timecount = timecount + sp.PeriodLength
                        timesincelasttest = timesincelasttest + sp.PeriodLength

                    While timecount < tasktime And spqueue.Count > 0 ' while we have not allocated enough time for that task, find a another study period 
                        'If studyperiodcounter > aweek.weeklylist.Count Then
                        '    aweek = weeks(weekcounter)
                        '    weekcounter = weekcounter + 1
                        '    studyperiodcounter = 0

                        'End If
                        'sp = aweek.weeklylist(studyperiodcounter)
                        sp = spqueue.Dequeue
                        studyperiodcounter = studyperiodcounter + 1
                            If sp.topic Is Nothing Then 'assign task 
                                sp.topic = t
                                atasktype = New cTasktype
                                atasktype = t.Taskstodo(tasktypename)
                                sp.task = atasktype.tasks(Int(Rnd() * atasktype.tasks.Count)) 'got a random task and allocate it to study period
                                timecount = timecount + sp.PeriodLength

                                timesincelasttest = timesincelasttest + sp.PeriodLength
                                'check if itis time for a test
                                Call checkiftesttime(thissubject, timecount, timesincelasttest, testneeded)
                            If testneeded = True And spqueue.Count > 0 Then
                                'need to find next free study period 
                                'sp = aweek.weeklylist(studyperiodcounter - 1)
                                sp = spqueue.Dequeue
                                studyperiodcounter = studyperiodcounter + 1

                                If sp.topic Is Nothing Then 'And sp.PeriodLength > 30 Then 'assign test 
                                    Dim testtasktype As New cTasktype
                                    testtasktype.TasktypeName = "do test"
                                End If
                            End If
                        End If
                        End While 'loop finishes when time timecount >= task time  ' timecount tracks the time allocated so far for a task


                End If
                    'Dim aweek As cWeek
                    'aweek = weeks(weekcounter)
                    'weekcounter = weekcounter + 1
                    'studyperiodcounter = 0
                Loop Until timecount >= tasktime

        End If

    End Sub
    Sub checkiftesttime(ByVal subject As cSubject, ByVal timecount As Integer, ByRef tsl As Integer, ByRef testneeded As Boolean)
        Dim testinverval As Integer
        testinverval = subject.calculatetestsinterval
        If tsl >= testinverval Then
            'next study period needs to be a test
            tsl = 0
            testneeded = True
        End If
    End Sub

End Class
