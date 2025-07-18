Public Class cTopic
    ' a topic may not contain all of the tasktype
    Public TopicName As String
    Public priority As Integer
    Public Taskstodo As New Dictionary(Of String, cTasktype) ' type of task is the key eg. memory, value is a list of things to do, eg flash card etc '''''''''based on priority input
    Public totalTopicTimecounter As Integer ' how much time has been allocated so far 
    Public possibletasktypes As New List(Of cTasktype)
    Public Sub allocatetasks()
        Dim atask As cTasktype
        If priority = 5 Then
            Call addtodic("Practice", 30)
        ElseIf priority >= 3 And priority <= 4 Then
            Call addtodic("Understanding", 30)
            Call addtodic("Practice", 120)
        ElseIf priority >= 1 And priority <= 2 Then
            Call addtodic("Understanding", 120)
            Call addtodic("Memorise", 60)
            Call addtodic("Practice", 300)
        End If
    End Sub

    Sub addtodic(ByVal ttname As String, ByVal ttime As Integer)
        For Each t In possibletasktypes
            If t.TasktypeName = ttname Then
                t.Tasktime = ttime
                Taskstodo.Add(t.TasktypeName, t)
            End If
        Next
    End Sub
End Class
