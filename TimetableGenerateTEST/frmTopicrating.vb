Public Class frmTopicrating
    Public subject As cSubject
    Private Sub frmTopicrating_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Public Sub Showtopics(ByRef asubject As cSubject)
        Dim coord As Point
        Dim counter As Integer = 0
        subject = asubject
        For Each t In asubject.Topiclist
            counter = counter + 1

            Dim alabel As New Label
            coord.X = 12
            coord.Y = 59 + ((15 + 10) * counter)
            Panel1.Controls.Add(alabel)
            alabel.Location = coord
            alabel.Text = t.TopicName
            Dim atextbox As New TextBox
            atextbox.Name = t.TopicName
            coord.X = 200
            coord.Y = 59 + ((15 + 10) * counter)
            Panel1.Controls.Add(atextbox)
            atextbox.Location = coord
        Next

    End Sub

    ' if the user input the confidence level, assign confidence level to each topic priority
    ' if the topic that is not rated 0, to revision topic
    Private Sub Button1_click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim todelete As New List(Of cTopic)
        For Each t In subject.Topiclist
            For Each c In Panel1.Controls
                If c.name = t.TopicName Then
                    t.priority = Val(c.text)
                End If
            Next
        Next
        For counter = 0 To subject.Topiclist.Count - 1
            If subject.Topiclist(counter).priority = 0 Then
                todelete.Add(subject.Topiclist(counter))
            End If
        Next
        For Each d In todelete
            subject.Topiclist.Remove(d)
        Next
        Me.Close()
    End Sub




End Class