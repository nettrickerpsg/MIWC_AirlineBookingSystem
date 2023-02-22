Public Class PaymentRecords

    Private Sub PaymentRecords_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChooseReport.Hide()
        loadpaymenttable()
        datepicker.Format = DateTimePickerFormat.Custom
        datepicker.CustomFormat = "dd/MM/yyyy"
        dgvpayments.ColumnHeadersHeight = 30
        For Each column As DataGridViewColumn In dgvpayments.Columns
            column.Width = 150
        Next
    End Sub

    Sub loadpaymenttable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT tbltransaction.TRN_ID AS INVOICE_No, PAY_ID  AS PAYMENT_No, Pay_Purpose AS Purpose, " & _
            "Trn_Date AS DATE, Trn_Time AS TIME, CUS_ID AS CUSTOMER_No,Pay_BC_Count AS BC_Ticket, " & _
            "Pay_EC_Count AS EC_Ticket, Pay_Mode AS Payment_Mode,Pay_SubTotal AS Sub_Total, " & _
            "Pay_VAT AS VAT, Pay_ServiceFee AS Service_Fee, Pay_Discount_Type AS Discount_Type, " & _
            "Pay_Discount_NUMorID AS Discount_No,Pay_Discount AS Discount, Pay_Total AS TOTAL,  EMP_ID AS CASHIER " & _
            "FROM tblpayment LEFT JOIN tbltransaction ON tblpayment.TRN_ID = tbltransaction.TRN_ID"
            adapt.SelectCommand = command
            tblpaymenttrans.Clear()
            adapt.Fill(tblpaymenttrans)
            dgvpayments.DataSource = tblpaymenttrans
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub btnlaodreport_Click(sender As Object, e As EventArgs) Handles btnlaodreport.Click
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT tbltransaction.TRN_ID AS INVOICE_No, PAY_ID  AS PAYMENT_No, Pay_Purpose AS Purpose, " & _
            "Trn_Date AS DATE, Trn_Time AS TIME, CUS_ID AS CUSTOMER_No,Pay_BC_Count AS BC_Ticket, " & _
            "Pay_EC_Count AS EC_Ticket, Pay_Mode AS Payment_Mode,Pay_SubTotal AS Sub_Total, " & _
            "Pay_VAT AS VAT, Pay_ServiceFee AS Service_Fee, Pay_Discount_Type AS Discount_Type, " & _
            "Pay_Discount_NUMorID AS Discount_No,Pay_Discount AS Discount, Pay_Total AS TOTAL,  EMP_ID AS CASHIER " & _
            "FROM tblpayment LEFT JOIN tbltransaction ON tblpayment.TRN_ID = tbltransaction.TRN_ID WHERE Trn_Date= '" & datepicker.Text & "'"
            adapt.SelectCommand = command
            tblpaymenttrans.Clear()
            adapt.Fill(tblpaymenttrans)
            dgvpayments.DataSource = tblpaymenttrans
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        loadpaymenttable()
    End Sub

    Private Sub dgvpayments_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgvpayments.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub PaymentRecords_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
            ChooseReport.Show()
            ChooseReport.BringToFront()
        End If
    End Sub
End Class