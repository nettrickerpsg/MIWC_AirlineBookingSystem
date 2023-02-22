Imports MySql.Data.MySqlClient
Imports Microsoft.Reporting.WinForms

Module Connection_Module
    Public conn As New MySqlConnection
    Public command As New MySqlCommand
    Public adapt As New MySqlDataAdapter
    Public records As New DataSet
    Public sortable As New DataTable
    Public flhttable As New DataTable
    Public destable As New DataTable
    Public plntable As New DataTable
    Public tblflightsettings As New DataTable
    Public tblcus As New DataTable
    Public tbltrn As New DataTable
    Public tbltkt As New DataTable
    Public tktcancellation As New DataTable
    Public tblpass As New DataTable
    Public tblpaymenttrans As New DataTable

    Sub Opencon()
        conn.ConnectionString = "server=localhost;username=root;password=123456;database=db_airlinebooking"
        conn.Open()
    End Sub
End Module
