Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim employees As New List(Of Employee) From {
           New Employee With {.FirstName = "John Limuel", .LastName = "Saxton", .Department = "IT"},
           New Employee With {.FirstName = "Kurt", .LastName = "Doneda", .Department = "IT"},
           New Employee With {.FirstName = "Williard", .LastName = "Ramirez", .Department = "Sales"},
           New Employee With {.FirstName = "Chloe", .LastName = "Baawa", .Department = "Electronics"},
           New Employee With {.FirstName = "Gian", .LastName = "Tria", .Department = "Electronics"}
       }

        Dim salesEmployees = employees _
            .Where(Function(emp) emp.Department = "IT") _
            .OrderBy(Function(emp) emp.LastName)

        ListBox1.Items.Clear()

        For Each emp In salesEmployees
            ListBox1.Items.Add($"{emp.LastName}, {emp.FirstName} - {emp.Department}")
        Next
    End Sub
End Class
Public Class Employee
    Public Property FirstName As String
    Public Property LastName As String
    Public Property Department As String
End Class
