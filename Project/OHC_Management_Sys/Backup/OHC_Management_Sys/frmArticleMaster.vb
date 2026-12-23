Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration

Public Class frmArticleMaster
    Dim app As New AppSettingsReader()
    Dim strL As String = app.GetValue("con", GetType(String))
    Dim conL As New SqlConnection(strL)

    Dim str As String = app.GetValue("conL", GetType(String))
    Dim con As New SqlConnection(str)

    Public Sub clear()
        txtsort.Text = ""
        txtepi.Text = ""
        txtppi.Text = ""
        txtwarp.Text = ""
        txtweft.Text = ""
        txtsort.Focus()
    End Sub

    Public Sub load_data()
        Try
            Dim Sql As String = ""
            conL.Open()
            Sql = "select TOP 100 ID,Sort_no,Warp_count,Weft_count,EPI,PPI from Article order by ID desc"
            Dim adp As New SqlDataAdapter(Sql, conL)
            Dim ds As New DataSet
            adp.Fill(ds, "Table(0)")
            dgvArticle.DataSource = ds.Tables(0)
            dgvArticle.Refresh()
            conL.Close()
        Catch ex As Exception
            conL.Close()
        End Try
    End Sub

    Public Sub load_data_Srch()
        Try
            Dim Sql As String = ""
            conL.Open()
            Sql = "select TOP 100 ID,Sort_no,Warp_count,Weft_count,EPI,PPI from Article where Sort_no like '%" & txtsrch.Text.ToUpper & "%' order by ID desc"
            Dim adp As New SqlDataAdapter(Sql, conL)
            Dim ds As New DataSet
            adp.Fill(ds, "Table(0)")
            dgvArticle.DataSource = ds.Tables(0)
            dgvArticle.Refresh()
            conL.Close()
        Catch ex As Exception
            conL.Close()
        End Try
    End Sub

    Private Sub dgvArticle_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvArticle.CellClick
        Try
            Dim row As DataGridViewRow = dgvArticle.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            txtsort.Text = row.Cells(1).Value
            txtwarp.Text = row.Cells(2).Value
            txtweft.Text = row.Cells(3).Value
            txtepi.Text = row.Cells(4).Value
            txtppi.Text = row.Cells(5).Value

            btnupd.Enabled = True
            btndel.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvArticle_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvArticle.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvArticle.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            txtsort.Text = row.Cells(1).Value
            txtwarp.Text = row.Cells(2).Value
            txtweft.Text = row.Cells(3).Value
            txtepi.Text = row.Cells(4).Value
            txtppi.Text = row.Cells(5).Value

            btnupd.Enabled = True
            btndel.Enabled = True
        Catch ex As Exception
        End Try
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from Article"
            Dim com As SqlCommand = New SqlCommand(q, conL)
            conL.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                id = rd.GetValue(0)
                id = id + 1
            End If
            conL.Close()
        Catch ex As Exception
            id = 1
            conL.Close()
        End Try
        txtid.Text = id.ToString
    End Sub


    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Private Sub frmArticleMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()
        If txtepi.Text <> "" And txtppi.Text <> "" And txtid.Text <> "" And txtsort.Text <> "" And txtwarp.Text <> "" And txtweft.Text <> "" Then
            Try
                Dim q As String = "insert into Article values(" & txtid.Text & ",'" & txtsort.Text.ToUpper & "','" & txtwarp.Text & "','" & txtweft.Text & "','" & txtepi.Text & "','" & txtppi.Text & "','" & Date.Now.ToString & "','0')"
                Dim com As SqlCommand = New SqlCommand(q, conL)
                conL.Open()
                com.ExecuteNonQuery()
                conL.Close()
                MsgBox("Article Data Added Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                txtsort.Focus()
            Catch ex As Exception
                conL.Close()
            End Try
        End If
    End Sub

    Private Sub btnupd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupd.Click
        If txtepi.Text <> "" And txtppi.Text <> "" And txtid.Text <> "" And txtsort.Text <> "" And txtwarp.Text <> "" And txtweft.Text <> "" Then
            Try
                Dim q As String = "update Article set Warp_count='" & txtwarp.Text & "',Weft_count='" & txtweft.Text & "',EPI=" & txtepi.Text & ",PPI=" & txtppi.Text & " where ID=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, conL)
                conL.Open()
                com.ExecuteNonQuery()
                conL.Close()
                MsgBox("Article Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupd.Enabled = False
                btndel.Enabled = False
                txtsort.Focus()
            Catch ex As Exception
                conL.Close()
            End Try
        End If
    End Sub

    Private Sub txtsrch_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtsrch.KeyPress
        If txtsrch.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Call load_data_Srch()
        ElseIf txtsrch.Text = "" Then
            Call load_data()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Dim q = "update Manual_OHOperation set Oper='BR'"
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "update OHOperation_Command set Oper='BR'"
            com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "update OH_ManualOper_Status set manualSt='0'"
            com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "UPDATE OHStatus_Data SET STATUS='0',STATUSCODE='I'"
            com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "delete from OHOperate_Request_Data"
            com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "delete from OHRequest_Queue_Data"
            com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "delete from OHStart_Request_Data"
            com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
            MsgBox("OH-Crane Data reset!", MsgBoxStyle.Information)
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub btndel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndel.Click
        If txtepi.Text <> "" And txtppi.Text <> "" And txtid.Text <> "" And txtsort.Text <> "" And txtwarp.Text <> "" And txtweft.Text <> "" Then
            Try
                Dim q As String = "delete from Article where ID=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, conL)
                conL.Open()
                com.ExecuteNonQuery()
                conL.Close()
                MsgBox("Article Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupd.Enabled = False
                btndel.Enabled = False
                txtsort.Focus()
            Catch ex As Exception
                conL.Close()
            End Try
        End If
    End Sub
End Class