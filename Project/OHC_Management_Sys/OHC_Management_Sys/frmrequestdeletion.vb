Imports System.Configuration
Imports System.Data.SqlClient

Public Class frmrequestdeletion

    Dim app As New AppSettingsReader()
    Dim strL As String = app.GetValue("conL", GetType(String))
    Dim con As New SqlConnection(strL)
    Dim sCommand As SqlCommand
    Dim sAdapter As SqlDataAdapter
    Dim sBuilder As SqlCommandBuilder
    Dim sDs As DataSet
    Dim sTable As DataTable
    Private Sub frmrequestdeletion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim sql As String = "select distinct OHC from OHC_Data"
            con.Open()
            sCommand = New SqlCommand(sql, con)
            Dim rd = sCommand.ExecuteReader

            While rd.Read

                cmbCrane.Items.Add(rd.GetValue(0))

            End While



            con.Close()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbCrane_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbCrane.SelectedIndexChanged

        Call fill()


    End Sub
    Sub fill()

        Dim sql1 As String = "SELECT requestid,OHCrane,LPS_FRom_No,reqdt,reqtime,deviceID,Operator FROM OHRequest_Queue_Data where OHCrane='" & cmbCrane.Text & "'"
        con.Open()
        sCommand = New SqlCommand(sql1, con)
        sAdapter = New SqlDataAdapter(sCommand)
        sBuilder = New SqlCommandBuilder(sAdapter)
        sDs = New DataSet()
        sAdapter.Fill(sDs, "request")
        sTable = sDs.Tables("request")
        con.Close()
        DataGridView1.DataSource = sDs.Tables("request")

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you Sure? Do you want to Delete Requests", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then


            Try

                Dim q1 = "select * from OHRequest_Queue_Data where OHCrane='" & cmbCrane.Text.Trim() & "'"
                con.Open()
                sCommand = New SqlCommand(q1, con)
                Dim rd = sCommand.ExecuteReader
                If rd.Read Then

                    rd.Close()
                    Dim qu = "delete from OHRequest_Queue_Data where OHCrane='" & cmbCrane.Text.Trim() & "'"
                    sCommand = New SqlCommand(qu, con)
                    sCommand.ExecuteNonQuery()

                    Dim qt = "update OHStatus_Data set statusCode='I' where OHCrane='" & cmbCrane.Text.Trim() & "'"
                    sCommand = New SqlCommand(qt, con)
                    sCommand.ExecuteNonQuery()

                End If
                con.Close()
                Call fill()

            Catch ex As Exception

                con.Close()
                MsgBox(ex.Message)
            End Try

        End If
    End Sub
End Class