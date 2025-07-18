Public Class cStudyPeriod
    Public topic As cTopic
    Public task As String
    Public StudyDate As Date
    Public starttime As String 'eg starttime
    Public PeriodLength As Integer 'use minite, eg 60mins, 30mins
    Public TimeType As String 'could be worked out but storing for ease of retrieval, eg morning, afternoon, evening
    Public DisplayPanel As New Panel
    Public Sub showpanel(ByRef timetableform As Form)
        Dim periodpanel As New Panel
    End Sub
End Class
