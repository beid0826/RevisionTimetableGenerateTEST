Public Class cSubject
    Public SubjectName As String
    Public CurrentGrade As String
    Public TargetGrade As String
    Public Topiclist As New List(Of cTopic)
    Public totalstudytimecounter As Integer ' when = 5n, put a test (tasktype), 60mins
    Function calculatltotalrevisiontime()
        Dim totaltime As Integer
        For Each t In Topiclist
            For Each task In t.Taskstodo
                totaltime = totaltime + task.Value.Tasktime
            Next
        Next
        Return totaltime
    End Function
    Public Function calculatenumoftests()
        Dim numtests As Single
        numtests = Math.Ceiling(calculatltotalrevisiontime() / Topiclist.Count) ' rounds up
        Return numtests

    End Function
    Public Function calculatetestsinterval()
        Dim testinterval As Integer
        testinterval = calculatltotalrevisiontime() / calculatenumoftests()
        Return testinterval
    End Function
End Class
